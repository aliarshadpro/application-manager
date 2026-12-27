using AliArshadPro.ApplicationManager.Api.Controllers;
using AliArshadPro.ApplicationManager.Common.Constants;
using AliArshadPro.ApplicationManager.Common.Services.Headers;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AliArshadPro.ApplicationManager.Api.Filters;

public class HeaderFilter(IHeaderService headerService) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var tenantIdParam = context.HttpContext.Request.Headers[HeaderServiceConstants.TenantId].FirstOrDefault();
        var routeDetails = context.HttpContext.GetEndpoint();
        if (routeDetails is null) goto Execute;
        var routeString = routeDetails.DisplayName;
        if (routeString!.Contains(nameof(TenantsController).Replace(HeaderServiceConstants.Controller, string.Empty))) goto Execute;
        if (string.IsNullOrWhiteSpace(tenantIdParam)) throw new ValidationException(ValidationExceptionConstants.TenantIdNotInHeaderException);
        var tenantId = Guid.Parse(tenantIdParam!);
        headerService.SetTenantId(tenantId);

    Execute:
        await next();
    }

}