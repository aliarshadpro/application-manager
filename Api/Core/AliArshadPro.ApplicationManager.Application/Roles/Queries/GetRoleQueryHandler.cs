using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.Roles.Queries;

public class GetRoleQueryHandler(RoleManager<ApplicationRole> roleManager, RoleMapper roleMapper) : IQueryHandler<GetRoleQuery, Response<RoleDto>>
{
    public async Task<Response<RoleDto>> Handle(GetRoleQuery request, CancellationToken cancellationToken)
    {
        var role = await roleManager.Roles
            .Include(r => r.Permissions)
            .AsNoTracking()
            .SingleOrDefaultAsync(roles => roles.Id.Equals(request.Id), cancellationToken);

        if (role == null)
        {
            return Response<RoleDto>.Fail("Role not found.");
        }

        var roleDto = roleMapper.ApplicationRoleToRoleDto(role);

        return Response<RoleDto>.Success(roleDto);
    }
}