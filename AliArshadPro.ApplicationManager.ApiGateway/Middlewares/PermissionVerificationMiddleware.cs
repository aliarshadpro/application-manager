using System.Security.Claims;
using System.Text.Json;
using System.Text.RegularExpressions;
using AliArshadPro.ApplicationManager.ApiGateway.Configs;
using AliArshadPro.ApplicationManager.ApiGateway.Services;
using AliArshadPro.ApplicationManager.Common.Enums;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace AliArshadPro.ApplicationManager.ApiGateway.Middlewares;

/// <summary>
/// Enforces permissions whose ApiEndpoint and HttpVerb are set in the database, matched against the path
/// the gateway receives. Requests with no mapping pass through (unless StrictMode); the backend services
/// still apply their own authorization.
/// </summary>
public class PermissionVerificationMiddleware(
    RequestDelegate next,
    ILogger<PermissionVerificationMiddleware> logger,
    IOptions<PermissionVerificationConfig> configOptions)
{
    private readonly PermissionVerificationConfig _config = configOptions.Value;

    public async Task InvokeAsync(HttpContext context, IPermissionService permissionService, IMemoryCache cache)
    {
        if (!_config.Enabled
            || HttpMethods.IsOptions(context.Request.Method)
            || IsAdditionalPublicPath(context.Request.Path))
        {
            await next(context);
            return;
        }

        string? requiredPermission;
        try
        {
            requiredPermission = await GetRequiredPermissionAsync(context.Request, permissionService, cache);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error resolving permission for {Method} {Path}",
                context.Request.Method, context.Request.Path);
            await RespondWithForbidden(context, "Permission verification failed");
            return;
        }

        if (requiredPermission is null)
        {
            if (_config.StrictMode && context.User.Identity?.IsAuthenticated == true)
            {
                await RespondWithForbidden(context, "No permission requirement defined for this endpoint");
                return;
            }

            await next(context);
            return;
        }

        if (!TokenToHeaderMiddleware.ExtractPermissions(context.User)
                .Contains(requiredPermission, StringComparer.OrdinalIgnoreCase))
        {
            logger.LogWarning("User {UserId} denied {Method} {Path}: missing permission {Permission}",
                context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value, context.Request.Method,
                context.Request.Path, requiredPermission);
            await RespondWithForbidden(context, $"Permission '{requiredPermission}' is required for this operation");
            return;
        }

        if (_config.LogPermissionAttempts)
        {
            logger.LogDebug("Permission {Permission} granted for {Method} {Path}",
                requiredPermission, context.Request.Method, context.Request.Path);
        }

        await next(context);
    }

    private async Task<string?> GetRequiredPermissionAsync(
        HttpRequest request, IPermissionService permissionService, IMemoryCache cache)
    {
        // Exact name match only: Enum.TryParse would also accept numeric strings as methods
        var verb = Enum.GetValues<HttpVerbs>().Cast<HttpVerbs?>()
            .FirstOrDefault(v => v.ToString()!.Equals(request.Method, StringComparison.OrdinalIgnoreCase));
        if (verb is null) return null;

        var mappings = await cache.GetOrCreateAsync($"permission_mappings_{verb}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_config.CacheDurationMinutes);
            return (await permissionService.GetMappedPermissionsAsync(verb.Value))
                .Select(p => new EndpointMapping(p.Name, NormalizePath(p.ApiEndpoint), ToPattern(p.ApiEndpoint)))
                .ToList();
        }) ?? [];

        var path = NormalizePath(request.Path.Value);
        return (mappings.FirstOrDefault(m => m.Endpoint.Equals(path, StringComparison.OrdinalIgnoreCase))
                ?? mappings.FirstOrDefault(m => m.Pattern.IsMatch(path)))?.Name;
    }

    // Trailing slashes route to the same endpoint, so they must not dodge a mapping
    private static string NormalizePath(string? path) => path?.TrimEnd('/') is { Length: > 0 } p ? p : "/";

    // /api/v1/users/{id} -> ^/api/v1/users/[^/]+$
    public static Regex ToPattern(string endpoint) => new(
        "^" + Regex.Replace(Regex.Escape(NormalizePath(endpoint)), @"\\\{[^}]*}", "[^/]+") + "$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private bool IsAdditionalPublicPath(PathString path) =>
        _config.AdditionalPublicPaths.Any(p => path.StartsWithSegments(p, StringComparison.OrdinalIgnoreCase));

    private static async Task RespondWithForbidden(HttpContext context, string message)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(new
        {
            error = "Forbidden",
            message,
            timestamp = DateTime.UtcNow,
            path = context.Request.Path.Value,
            method = context.Request.Method
        }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }

    private sealed record EndpointMapping(string Name, string Endpoint, Regex Pattern);
}
