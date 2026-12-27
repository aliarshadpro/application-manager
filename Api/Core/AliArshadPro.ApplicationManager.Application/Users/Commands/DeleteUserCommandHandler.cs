using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.Users.Commands;

public class DeleteUserCommandHandler(UserManager<ApplicationUser> userManager)
    : ICommandHandler<DeleteUserCommand, Response>
{
    public async Task<Response> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.Id.ToString());

        if (user == null)
        {
            return new Response
            {
                IsSuccess = false,
                Message = "User not found"
            };
        }

        var result = await userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            return new Response
            {
                IsSuccess = false,
                Message = "Failed to delete user",
                Errors = result.Errors.Select(e => e.Description).ToList()
            };
        }

        return new Response
        {
            IsSuccess = true,
            Message = "User deleted successfully"
        };
    }
}