namespace AliArshadPro.ApplicationManager.Common.Services.Headers;

public interface IHeaderService
{
    void SetTenantId(Guid tenantId);

    Guid GetTenantId();

    string GetUserName();

    Guid GetUserId();
}