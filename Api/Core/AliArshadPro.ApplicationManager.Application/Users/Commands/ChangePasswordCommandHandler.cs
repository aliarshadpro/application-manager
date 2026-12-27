using AliArshadPro.ApplicationManager.Application.CurrentUsers;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.Users.Commands;

public class ChangePasswordCommandHandler(
    UserManager<ApplicationUser> userManager,
    ILoggedInUserService loggedInUserService) : ICommandHandler<ChangePasswordCommand, Response>
{
    public async Task<Response> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await loggedInUserService.GetCurrentUserAsync();

        if (user == null)
        {
            return Response.Fail("Un Authorized");
        }

        var isOldPasswordOk = await userManager.CheckPasswordAsync(user, request.ChangePassword.OldPassword);
        if (!isOldPasswordOk)
        {
            return Response.Fail("Mismatched Old Password");
        }

        var result = await userManager.ChangePasswordAsync(user, request.ChangePassword.OldPassword, request.ChangePassword.NewPassword);

        return result.Succeeded ? Response.Success("Password Changed Successfully") : Response.Fail(string.Join(", ", result.Errors.Select(x => x.Description)));
    }
}