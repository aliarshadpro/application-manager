using System.Security.Claims;
using System.Text.Json;
using AliArshadPro.ApplicationManager.Api.Options;
using AliArshadPro.ApplicationManager.Common.Helpers;
using Microsoft.Extensions.Options;

namespace AliArshadPro.ApplicationManager.Api.Middlewares;

public class InternalAuthenticationMiddleware(RequestDelegate next, IOptions<GatewayOptions> gatewayOptions)
{
    private static readonly string[] PublicPathPrefixes = ["/connect", "/scalar", "/openapi"];

    public async Task InvokeAsync(HttpContext context)
    {
        // Allow anonymous access to public endpoints (auth endpoints + API documentation).
        // Whole-segment prefix match, so /connections or /api/v1/x/openapi stay protected.
        if (PublicPathPrefixes.Any(p => context.Request.Path.StartsWithSegments(p, StringComparison.OrdinalIgnoreCase)))
        {
            await next(context);
            return;
        }

        // Verify the request came from the API Gateway and its identity headers were not altered
        var secret = gatewayOptions.Value.SignatureSecret is { Length: > 0 } configuredSecret
            ? configuredSecret
            : throw new InvalidOperationException("Gateway:SignatureSecret is not configured.");
        var headers = context.Request.Headers;
        if (!GatewayIdentitySignature.IsValid(
                secret,
                headers[GatewayIdentitySignature.TimestampHeader].FirstOrDefault(),
                headers[GatewayIdentitySignature.SignatureHeader].FirstOrDefault(),
                h => headers[h].ToString(),
                DateTimeOffset.UtcNow))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Direct access not allowed");
            return;
        }

        // Extract user information from trusted headers
        var userId = context.Request.Headers["X-User-Id"].FirstOrDefault();
        var userName = context.Request.Headers["X-User-Name"].FirstOrDefault();
        var tenantId = context.Request.Headers["X-Tenant-Id"].FirstOrDefault();
        var rolesJson = context.Request.Headers["X-User-Roles"].FirstOrDefault();
        var permissionsCsv = context.Request.Headers["X-User-Permissions"].FirstOrDefault();
        var permissionsListJson = context.Request.Headers["X-User-Permissions-List"].FirstOrDefault();

        if (!string.IsNullOrEmpty(userId))
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, userId),
                new(ClaimTypes.Name, userName ?? ""),
                new("tenant_id", tenantId ?? ""),
                new("roles", rolesJson ?? ""),
                new("permissions", permissionsCsv ?? "")
            };

            // Add roles
            if (!string.IsNullOrEmpty(rolesJson))
            {
                var roles = JsonSerializer.Deserialize<List<string>>(rolesJson);
                foreach (var role in roles ?? new List<string>())
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }

            // Add permission claims (support CSV and JSON list)
            var permissionValues = new List<string>();
            if (!string.IsNullOrWhiteSpace(permissionsCsv))
            {
                permissionValues.AddRange(permissionsCsv.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));
            }
            if (!string.IsNullOrWhiteSpace(permissionsListJson))
            {
                try
                {
                    var jsonList = JsonSerializer.Deserialize<List<string>>(permissionsListJson);
                    if (jsonList != null)
                    {
                        permissionValues.AddRange(jsonList);
                    }
                }
                catch { /* ignore */ }
            }

            foreach (var p in permissionValues.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                claims.Add(new Claim("permission", p));
            }

            // Create identity from headers
            var identity = new ClaimsIdentity(claims, "Internal");
            var principal = new ClaimsPrincipal(identity);
            context.User = principal;
        }

        await next(context);
    }
}
