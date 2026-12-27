using Microsoft.AspNetCore.Mvc.Filters;

namespace AliArshadPro.ApplicationManager.Api.Attributes;

public class ApiKeyAuthAttribute : Attribute, IAsyncActionFilter
{
    public const string ApiKey = "ApiKey";
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue(ApiKey, out var potentialApiKey))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var configuration = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
        var apiKey = configuration.GetValue<string>(nameof(ApiKey));
        if (string.IsNullOrWhiteSpace(apiKey) || !string.Equals(apiKey, potentialApiKey))
        {
            context.Result = new UnauthorizedResult();
            return;
        }
        await next();
    }
}
