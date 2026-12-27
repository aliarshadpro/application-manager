using System.IdentityModel.Tokens.Jwt;

namespace AliArshadPro.ApplicationManager.ApiGateway.Middlewares;

public class TokenDebuggingMiddleware(RequestDelegate next, ILogger<TokenDebuggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLowerInvariant();

        // Skip noisy logging for preflight and known public endpoints
        if (string.Equals(context.Request.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            await next(context);
            return;
        }

        var publicPaths = new[]
        {
            "/connect/token",
            "/connect/authorize",
            "/connect/introspect",
            "/connect/revocation",
            "/.well-known",
            "/account",
            "/health",
            "/swagger",
            "/api/v1/account"
        };

        if (publicPaths.Any(p => path?.Contains(p) == true))
        {
            await next(context);
            return;
        }

        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

        if (!string.IsNullOrEmpty(authHeader))
        {
            logger.LogInformation("Authorization Header: {AuthHeader}", authHeader);

            if (authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Substring("Bearer ".Length).Trim();
                logger.LogInformation("Token: {Token}", token[..Math.Min(50, token.Length)] + "...");

                // Decode JWT without validation to see claims
                try
                {
                    var handler = new JwtSecurityTokenHandler();
                    var jsonToken = handler.ReadJwtToken(token);

                    logger.LogInformation("Token Claims:");
                    foreach (var claim in jsonToken.Claims)
                    {
                        logger.LogInformation("  {Type}: {Value}", claim.Type, claim.Value);
                    }

                    logger.LogInformation("Token Issuer: {Issuer}", jsonToken.Issuer);
                    logger.LogInformation("Token Audiences: {Audiences}", string.Join(", ", jsonToken.Audiences));
                    logger.LogInformation("Token Expires: {Expires}", jsonToken.ValidTo);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to decode JWT token");
                }
            }
        }
        else
        {
            // Reduce noise: only log missing header as Debug for non-public paths
            logger.LogDebug("No Authorization header found for {Path}", path);
        }

        await next(context);
    }
}
