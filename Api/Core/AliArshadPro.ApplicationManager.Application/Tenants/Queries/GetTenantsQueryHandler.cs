using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Tenants.Dto;
using AliArshadPro.ApplicationManager.Common.Extensions;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Tenants.Queries;

public class GetTenantsQueryHandler(ApplicationDbContext context, TenantMapper tenantMapper)
    : IQueryHandler<GetTenantsQuery, Response<PagedResponse<TenantDto>>>
{
    public async Task<Response<PagedResponse<TenantDto>>> Handle(GetTenantsQuery request, CancellationToken cancellationToken)
    {
        var tenants = from t in context.Tenants.Where(x => !x.OrganizationName.Equals("default")).AsNoTracking()
            select t;

        if (!string.IsNullOrWhiteSpace(request.PagedRequest.Search))
        {
            tenants = tenants.Where(t => t.OrganizationName.Contains(request.PagedRequest.Search));
        }

        var result = await tenants
            .OrderByDescending(t => t.CreatedDate)
            .PageBy(request.PagedRequest.PageNumber, request.PagedRequest.PageSize)
            .ToListAsync(cancellationToken);
        var mappedResult = result.Select(tenantMapper.TenantToTenantDto).ToList();
        return Response<PagedResponse<TenantDto>>.Success(new PagedResponse<TenantDto>
        {
            Data = mappedResult,
            TotalRecords = await tenants.CountAsync(cancellationToken)
        });
    }
}
