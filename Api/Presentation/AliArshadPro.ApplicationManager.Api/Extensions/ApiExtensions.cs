using System.Text.Json;
using AliArshadPro.ApplicationManager.Api.HealthChecks;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace AliArshadPro.ApplicationManager.Api.Extensions;

public static class ApiExtensions
{
    public static void CheckHealth(this IApplicationBuilder app)
    {
        app.UseHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = async (context, report) =>
            {
                context.Response.ContentType = "application/json";
                var response = new HealthCheckResponse
                {
                    Status = report.Status.ToString(),
                    Duration = report.TotalDuration,
                    Checks = report.Entries.Select(x => new HealthCheck
                    {
                        Status = x.Value.Status.ToString(),
                        Component = x.Key,
                        Description = x.Value.Description
                    })
                };
                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        });
    }
}