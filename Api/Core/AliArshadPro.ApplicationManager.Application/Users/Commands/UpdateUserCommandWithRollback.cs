using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Users.Commands;

/// <summary>
/// Update user command with rollback support
/// </summary>
public record UpdateUserCommandWithRollback(UpdateUserRequest UpdateUser) : ICommand<Response<UserDto>>
{
    public UpdateUserRequest UpdateUser
    {
        get => field;
        init => field = value;
    } = UpdateUser;
}