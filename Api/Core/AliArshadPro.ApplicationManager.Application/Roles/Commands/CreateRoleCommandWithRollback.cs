using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Roles.Commands;

/// <summary>
/// Create role command with rollback support
/// </summary>
public record CreateRoleCommandWithRollback(CreateRoleRequest CreateRole) : ICommand<Response>
{
    public CreateRoleRequest CreateRole
    {
        get => field;
        init => field = value;
    } = CreateRole;
}