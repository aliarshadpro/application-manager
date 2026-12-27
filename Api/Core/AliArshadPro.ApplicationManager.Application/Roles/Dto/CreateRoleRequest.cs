namespace AliArshadPro.ApplicationManager.Application.Roles.Dto;

public class CreateRoleRequest
{
    public string Name
    {
        get => field;
        set => field = value;
    } = null!;

    public Guid TenantId
    {
        get => field;
        set => field = value;
    }

    public List<Guid> PermissionIds
    {
        get => field;
        set => field = value;
    } = null!;
}