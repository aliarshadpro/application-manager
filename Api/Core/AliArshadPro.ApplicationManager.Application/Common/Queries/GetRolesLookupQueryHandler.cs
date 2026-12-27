using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Common.Queries;

public class GetRolesLookupQueryHandler(ApplicationDbContext context, ITenantService tenantService)
    : IQueryHandler<GetRolesLookupQuery, Response<List<LookupDto>>>
{
    public async Task<Response<List<LookupDto>>> Handle(GetRolesLookupQuery request, CancellationToken cancellationToken)
    {
        var currentTenant = tenantService.TenantId;
        var query = context.Roles.Cast<ApplicationRole>()
            .Where(x => x.IsActive && x.TenantId.Equals(currentTenant) && !x.IsDeleted);

        if (request.TenantId.HasValue)
        {
            query = query.Where(x => x.TenantId == request.TenantId.Value);
        }

        var roles = await query
            .Select(x => new LookupDto
            {
                Id = x.Id,
                Name = x.Name ?? string.Empty,
                Description = null,
                IsActive = x.IsActive
            })
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return Response<List<LookupDto>>.Success(roles);
    }
}