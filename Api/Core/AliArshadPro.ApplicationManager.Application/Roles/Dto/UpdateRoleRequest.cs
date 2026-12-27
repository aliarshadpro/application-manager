namespace AliArshadPro.ApplicationManager.Application.Roles.Dto;

public class UpdateRoleRequest : CreateRoleRequest
{
    public Guid Id
    {
        get => field;
        set => field = value;
    }
}