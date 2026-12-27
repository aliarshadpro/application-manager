using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Tenants.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Tenants.Queries;

public class GetTenantQueryHandler(ApplicationDbContext context, TenantMapper tenantMapper) : IQueryHandler<GetTenantQuery, Response<TenantDto>>
{
    public async Task<Response<TenantDto>> Handle(GetTenantQuery request, CancellationToken cancellationToken)
    {
        var tenant = await context.Tenants.AsNoTracking().SingleOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

        if (tenant == null) return Response<TenantDto>.Fail("Tenant not found.");

        var tenantDto = tenantMapper.TenantToTenantDto(tenant);
        return Response<TenantDto>.Success(tenantDto);
    }
}