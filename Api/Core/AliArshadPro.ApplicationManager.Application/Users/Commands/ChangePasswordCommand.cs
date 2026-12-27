using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Users.Commands;

public record ChangePasswordCommand(ChangePasswordRequest ChangePassword) : ICommand<Response>
{
    public ChangePasswordRequest ChangePassword
    {
        get => field;
        init => field = value;
    } = ChangePassword;
}