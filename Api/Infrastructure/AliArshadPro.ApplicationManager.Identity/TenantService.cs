using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using Microsoft.AspNetCore.Http;

namespace AliArshadPro.ApplicationManager.Identity;

public class TenantService(IHttpContextAccessor httpContext) : ITenantService
{
    public Guid TenantId =>
        httpContext.HttpContext?.Request.Headers["X-Tenant-Id"].FirstOrDefault() switch
        {
            { } tenantId when !string.IsNullOrWhiteSpace(tenantId) && Guid.TryParse(tenantId, out var parsedTenantId) => parsedTenantId,
            _ => throw new NullReferenceException("No Tenant Id In The Header passed")
        };
}