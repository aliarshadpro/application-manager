using System.Security.Claims;
using System.Text.Json;
using AliArshadPro.ApplicationManager.Common.Helpers;

namespace AliArshadPro.ApplicationManager.ApiGateway.Middlewares;

public class TokenToHeaderMiddleware(RequestDelegate next, ILogger<TokenToHeaderMiddleware> logger, IConfiguration configuration)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower();
        var isAuthPath = path?.StartsWith("/auth/") == true;

        // Only add user headers for non-auth requests
        if (!isAuthPath && context.User.Identity?.IsAuthenticated == true)
        {
            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = context.User.FindFirst("name")?.Value ?? "";
            var email = context.User.FindFirst(ClaimTypes.Email)?.Value;
            var permissions = ExtractPermissions(context.User);
            var roles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            var tenantId = context.Request.Headers["TenantId"].ToString();

            // Drop client-supplied identity headers so only values set below get signed
            foreach (var header in GatewayIdentitySignature.SignedHeaders)
                context.Request.Headers.Remove(header);

            // Add headers for downstream services
            if (!string.IsNullOrEmpty(userId))
                context.Request.Headers["X-User-Id"] = userId;

            if (!string.IsNullOrWhiteSpace(userName))
                context.Request.Headers["X-User-Name"] = userName;

            if (!string.IsNullOrEmpty(email))
                context.Request.Headers["X-User-Email"] = email;

            if (!string.IsNullOrWhiteSpace(tenantId))
                context.Request.Headers["X-Tenant-Id"] = tenantId;

            if (permissions.Any())
            {
                context.Request.Headers["X-User-Permissions"] = string.Join(",", permissions);
                context.Request.Headers["X-User-Permissions-List"] = JsonSerializer.Serialize(permissions);
            }

            if (roles.Any())
                context.Request.Headers["X-User-Roles"] = JsonSerializer.Serialize(roles);

            // Sign the identity headers so the backend can detect spoofing or tampering
            var secret = configuration["Internal:SignatureSecret"] is { Length: > 0 } configuredSecret
                ? configuredSecret
                : throw new InvalidOperationException("Internal:SignatureSecret is not configured.");
            var timestamp = GatewayIdentitySignature.CreateTimestamp(DateTimeOffset.UtcNow);
            context.Request.Headers[GatewayIdentitySignature.TimestampHeader] = timestamp;
            context.Request.Headers[GatewayIdentitySignature.SignatureHeader] = GatewayIdentitySignature.Compute(
                secret, timestamp, header => context.Request.Headers[header].ToString());

            logger.LogInformation(
                "Forwarding authenticated request for user {User} (ID: {UserId}, Tenant: {TenantId}) to {Path}",
                userName, userId, tenantId, context.Request.Path);
        }

        await next(context);
    }

    internal static List<string> ExtractPermissions(ClaimsPrincipal user)
    {
        var perms = new List<string>();

        // Collect both singular and plural claim types
        perms.AddRange(user.FindAll("permission").Select(c => c.Value));
        perms.AddRange(user.FindAll("permissions").Select(c => c.Value));

        // Some tokens may include a JSON list claim
        var listClaim = user.FindFirst("permissions_list")?.Value;
        if (!string.IsNullOrWhiteSpace(listClaim))
        {
            try
            {
                var fromJson = JsonSerializer.Deserialize<List<string>>(listClaim);
                if (fromJson != null)
                {
                    perms.AddRange(fromJson);
                }
            }
            catch
            {
                // ignore malformed JSON
            }
        }

        return perms.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }
}
