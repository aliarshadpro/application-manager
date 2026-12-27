using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Permissions.Commands;

public record UpdatePermissionCommand(UpdatePermissionRequest UpdatePermission) : ICommand<Response<PermissionDto>>
{
    public UpdatePermissionRequest UpdatePermission
    {
        get => field;
        init => field = value;
    } = UpdatePermission;
}