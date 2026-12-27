using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace AliArshadPro.ApplicationManager.ApiGateway.Middlewares;

public class SelectiveAuthenticationMiddleware(RequestDelegate next, ILogger<SelectiveAuthenticationMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower();

        // Define paths that DON'T require authentication (auth server endpoints + API docs)
        var publicPaths = new[]
        {
            "/connect/token",
            "/connect/authorize",
            "/.well-known/openid_configuration",
            "/.well-known/jwks",
            "/account/login",
            "/account/register",
            "/scalar",           // Scalar UI and assets
            "/openapi",           // OpenAPI JSON documents
            "/api/v1/proxy/refresh" // The endpoint itself requires Admin or the API's internal signature
        };

        var isPublicPath = publicPaths.Any(p => path?.Contains(p) == true);

        if (!isPublicPath)
        {
            // Always allow OPTIONS requests (CORS preflight)
            if (context.Request.Method.Equals("OPTIONS", StringComparison.OrdinalIgnoreCase))
            {
                var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                logger.LogInformation("CORS preflight request {Method} {Path} allowed",
                    context.Request.Method,
                    context.Request.Path);

                await next(context);
                return;
            }

            logger.LogInformation("Authenticating request for path: {Path}", path);

            // Try to authenticate
            var result = await context.AuthenticateAsync(JwtBearerDefaults.AuthenticationScheme);

            if (result.Succeeded && result.Principal != null)
            {
                logger.LogInformation("Authentication succeeded for user: {User}",
                    result.Principal.Identity?.Name ?? "Unknown");

                context.User = result.Principal;

                // Log claims for debugging
                foreach (var claim in result.Principal.Claims)
                {
                    logger.LogInformation("User Claim - {Type}: {Value}", claim.Type, claim.Value);
                }
            }
            else
            {
                logger.LogWarning("Authentication failed. Failure: {Failure}, Error: {Error}",
                    result.Failure?.Message, result.None);

                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized");
                return;
            }
        }
        else
        {
            logger.LogInformation("Skipping authentication for public path: {Path}", path);
        }

        await next(context);
    }
}
