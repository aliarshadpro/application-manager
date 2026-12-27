using Microsoft.AspNetCore.Mvc.Filters;

namespace AliArshadPro.ApplicationManager.Api.Attributes;

public class RequiredTenantIdHeaderAttribute : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        throw new NotImplementedException();
    }
}