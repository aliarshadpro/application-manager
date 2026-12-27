namespace AliArshadPro.ApplicationManager.Application.Permissions.Dto;

public class UpdatePermissionRequest : CreatePermissionRequest
{
    public Guid Id
    {
        get => field;
        set => field = value;
    }
}