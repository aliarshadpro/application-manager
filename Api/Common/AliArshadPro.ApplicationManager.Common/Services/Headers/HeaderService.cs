using Microsoft.AspNetCore.Http;

namespace AliArshadPro.ApplicationManager.Common.Services.Headers;

public class HeaderService(IHttpContextAccessor httpContextAccessor) : IHeaderService
{
    private Guid _tenantId;

    public Guid GetTenantId()
    {
        return _tenantId;
    }

    public void SetTenantId(Guid tanentId)
    {
        _tenantId = tanentId;
    }

    public string GetUserName()
    {
        var name = httpContextAccessor.HttpContext?.User?.Identity?.Name;
        if (!string.IsNullOrWhiteSpace(name))
        {
            return name;
        }
        return "Admin";
    }

    public Guid GetUserId()
    {
        var value = httpContextAccessor.HttpContext?.User?.Claims.FirstOrDefault(c => c.Type == "name")?.Value;
        return Guid.TryParse(value, out var userId) ? userId : Guid.Empty;
    }
}
