namespace AliArshadPro.ApplicationManager.Application.Tenants.Dto;

public class UpdateTenantRequest : CreateTenantRequest
{
    public Guid Id
    {
        get => field;
        set => field = value;
    }
}