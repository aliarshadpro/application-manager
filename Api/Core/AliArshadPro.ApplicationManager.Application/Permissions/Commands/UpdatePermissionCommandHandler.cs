using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Permissions.Commands;

public class UpdatePermissionCommandHandler(ApplicationDbContext context, PermissionMapper permissionMapper)
    : ICommandHandler<UpdatePermissionCommand, Response<PermissionDto>>
{
    public async Task<Response<PermissionDto>> Handle(UpdatePermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = await context.Permissions.FindAsync([request.UpdatePermission.Id], cancellationToken);

        if (permission == null)
        {
            return Response<PermissionDto>.Fail("Permission not found.");
        }

        var updated = permissionMapper.UpdatePermissionRequestToPermission(request.UpdatePermission);
        context.Entry(permission).CurrentValues.SetValues(updated);
        await context.SaveChangesAsync(cancellationToken);

        return Response<PermissionDto>.Success(permissionMapper.PermissionToPermissionDto(permission));
    }
}