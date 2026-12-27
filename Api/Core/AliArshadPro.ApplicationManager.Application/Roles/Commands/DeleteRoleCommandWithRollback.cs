using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Roles.Commands;

/// <summary>
/// Delete role command with rollback support
/// </summary>
public record DeleteRoleCommandWithRollback(Guid Id) : ICommand<Response>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;
}