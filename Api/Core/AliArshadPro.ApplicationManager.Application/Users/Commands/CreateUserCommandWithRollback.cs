using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Users.Commands;

/// <summary>
/// Create user command with rollback support
/// </summary>
public record CreateUserCommandWithRollback(CreateUserRequest CreateUser) : ICommand<Response<UserDto>>
{
    public CreateUserRequest CreateUser
    {
        get => field;
        init => field = value;
    } = CreateUser;
}