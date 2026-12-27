using System.Net;
using System.Text.Json;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Api.Middlewares;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger,
    IHostEnvironment env)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException)
        {
            // Request was canceled (e.g., client disconnected, timeout)
            // Don't try to write a response - just log and rethrow
            logger.LogWarning("Request was canceled");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);

            // Only try to send error response if response hasn't started
            if (!context.Response.HasStarted)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                var response = env.IsDevelopment()
                    ? new Response<bool>() { IsSuccess = false, Errors = new List<string>() { "Internal Server Error" }, Message = ex.Message }
                    : new Response<bool>() { IsSuccess = false, Errors = new List<string>() { "Internal Server Error" } };
                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

                var json = JsonSerializer.Serialize(response, options);

                await context.Response.WriteAsync(json);
            }
            else
            {
                // Response has already started, can't send error response
                logger.LogWarning("Cannot send error response - response has already started");
            }
        }
    }
}
