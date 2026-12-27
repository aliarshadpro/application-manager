using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Permissions.Commands;

public record CreatePermissionCommand(CreatePermissionRequest CreatePermission) : ICommand<Response>
{
    public CreatePermissionRequest CreatePermission
    {
        get => field;
        init => field = value;
    } = CreatePermission;
}