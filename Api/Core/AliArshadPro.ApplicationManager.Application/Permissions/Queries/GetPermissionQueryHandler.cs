using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Permissions.Queries;

public class GetPermissionQueryHandler(ApplicationDbContext context, PermissionMapper permissionMapper)
    : IQueryHandler<GetPermissionQuery, Response<PermissionDto>>
{
    public async Task<Response<PermissionDto>> Handle(GetPermissionQuery request, CancellationToken cancellationToken)
    {
        var permission = await context.Permissions
            .Include(p => p.Service)
            .SingleOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (permission == null)
        {
            return Response<PermissionDto>.Fail("Permission not found.");
        }

        var permissionDto = permissionMapper.PermissionToPermissionDto(permission);

        return Response<PermissionDto>.Success(permissionDto);
    }
}