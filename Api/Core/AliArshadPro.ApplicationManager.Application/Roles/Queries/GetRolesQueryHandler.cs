using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Common.Extensions;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.Roles.Queries;

public class GetRolesQueryHandler(RoleManager<ApplicationRole> roleManager, ITenantService tenantService, RoleMapper roleMapper) : IQueryHandler<GetRolesQuery, Response<PagedResponse<RoleDto>>>
{
    public async Task<Response<PagedResponse<RoleDto>>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
    {
        var tenantId = tenantService.TenantId;
        var roles = from r in roleManager.Roles.AsNoTracking()
            where r.TenantId.Equals(tenantId)
            select r;

        if (!string.IsNullOrWhiteSpace(request.PagedRequest.Search))
        {
            roles = roles.Where(r => r.Name != null && r.Name.Contains(request.PagedRequest.Search));
        }

        var result = await roles
            .OrderByDescending(r => r.CreatedDate)
            .PageBy(request.PagedRequest.PageNumber, request.PagedRequest.PageSize)
            .ToListAsync(cancellationToken);

        var mappedResult = result.Select(roleMapper.ApplicationRoleToRoleDto).ToList();

        return Response<PagedResponse<RoleDto>>.Success(new PagedResponse<RoleDto>
        {
            Data = mappedResult,
            TotalRecords = await roles.CountAsync(cancellationToken)
        });
    }
}
