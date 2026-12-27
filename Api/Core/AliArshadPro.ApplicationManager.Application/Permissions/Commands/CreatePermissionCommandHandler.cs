using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Permissions.Commands;

public class CreatePermissionCommandHandler(ApplicationDbContext context, PermissionMapper permissionMapper)
    : ICommandHandler<CreatePermissionCommand, Response>
{
    public async Task<Response> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = permissionMapper.CreatePermissionRequestToPermission(request.CreatePermission);

        await context.Permissions.AddAsync(permission, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        
        return Response.Success($"Permission {permission.Name} created successfully.");
    }
}