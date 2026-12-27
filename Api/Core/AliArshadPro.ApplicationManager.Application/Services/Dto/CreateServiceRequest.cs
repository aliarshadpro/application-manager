using AliArshadPro.ApplicationManager.Application.Permissions.Dto;

namespace AliArshadPro.ApplicationManager.Application.Services.Dto;

public class CreateServiceRequest
{
    public Guid ApplicationId
    {
        get => field;
        set => field = value;
    }

    public string Title
    {
        get => field;
        set => field = value;
    } = null!;

    public ICollection<CreatePermissionRequest> Permissions
    {
        get => field;
        set => field = value;
    } = new HashSet<CreatePermissionRequest>();
}