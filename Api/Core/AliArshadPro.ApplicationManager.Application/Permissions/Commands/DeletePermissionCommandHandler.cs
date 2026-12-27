using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Permissions.Commands;

public class DeletePermissionCommandHandler(ApplicationDbContext context)
    : ICommandHandler<DeletePermissionCommand, Response>
{
    public async Task<Response> Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = await context.Permissions.FindAsync([request.Id], cancellationToken);

        if (permission == null)
        {
            return Response.Fail("Permission not found.");
        }

        context.Permissions.Remove(permission);
        await context.SaveChangesAsync(cancellationToken);

        return Response.Success("Permission deleted successfully.");
    }
}