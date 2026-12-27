using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Tenants.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Tenants.Commands;

public class UpdateTenantCommandHandler(ApplicationDbContext context, TenantMapper tenantMapper)
    : ICommandHandler<UpdateTenantCommand, Response<TenantDto>>
{
    public async Task<Response<TenantDto>> Handle(UpdateTenantCommand request, CancellationToken cancellationToken)
    {
        var tenant = await context.Tenants.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == request.UpdateTenant.Id, cancellationToken);
        if (tenant == null)
        {
            return Response<TenantDto>.Fail("Tenant not found");
        }

        tenant = tenantMapper.UpdateTenantRequestToTenant(request.UpdateTenant);
        context.Tenants.Update(tenant);
        await context.SaveChangesAsync(cancellationToken);
        return Response<TenantDto>.Success(tenantMapper.TenantToTenantDto(tenant));
    }
}