using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Roles.Commands;

/// <summary>
/// Update role command with rollback support
/// </summary>
public record UpdateRoleCommandWithRollback(UpdateRoleRequest UpdateRole) : ICommand<Response<RoleDto>>
{
    public UpdateRoleRequest UpdateRole
    {
        get => field;
        init => field = value;
    } = UpdateRole;
}