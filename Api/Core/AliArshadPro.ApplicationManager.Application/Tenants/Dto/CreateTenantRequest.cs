namespace AliArshadPro.ApplicationManager.Application.Tenants.Dto;

public class CreateTenantRequest
{
    public string OrganizationName
    {
        get => field;
        set => field = value;
    } = null!;

    public string Url
    {
        get => field;
        set => field = value;
    } = null!;
}