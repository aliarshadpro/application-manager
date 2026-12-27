using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Tenants.Commands;

public class CreateTenantCommandHandler(ApplicationDbContext context, TenantMapper tenantMapper)
    : ICommandHandler<CreateTenantCommand, Response>
{
    public async Task<Response> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
    {
        var tenant = tenantMapper.CreateTenantRequestToTenant(request.CreateTenant);

        await context.Tenants.AddAsync(tenant, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
        return Response.Success($"Tenant {tenant.OrganizationName} created successfully.");
    }
}