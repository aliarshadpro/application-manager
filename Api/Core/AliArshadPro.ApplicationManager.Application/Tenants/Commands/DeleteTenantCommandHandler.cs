using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Tenants.Commands;

public class DeleteTenantCommandHandler(ApplicationDbContext context) : ICommandHandler<DeleteTenantCommand, Response>
{
    public async Task<Response> Handle(DeleteTenantCommand request, CancellationToken cancellationToken)
    {
        var tenant = await context.Tenants.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (tenant == null || tenant.OrganizationName.Equals("default")) return Response.Fail($"Tenant with ID {request.Id} not found.");

        context.Tenants.Remove(tenant);
        await context.SaveChangesAsync(cancellationToken);

        return Response.Success($"Tenant with ID {request.Id} deleted successfully.");
    }
}