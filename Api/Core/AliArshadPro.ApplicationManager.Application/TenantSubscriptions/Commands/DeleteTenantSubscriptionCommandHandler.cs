using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Commands;

public class DeleteTenantSubscriptionCommandHandler(
    ApplicationDbContext context,
    ITenantService tenantService)
    : ICommandHandler<DeleteTenantSubscriptionCommand, Response>
{
    public async Task<Response> Handle(DeleteTenantSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var tenantSubscription = await context.TenantSubscriptions
            .SingleOrDefaultAsync(ts => ts.Id == request.Id && ts.TenantId == tenantService.TenantId, cancellationToken);

        if (tenantSubscription == null)
        {
            return Response.Fail("Tenant subscription not found.");
        }

        var hasUsers = await context.Users
            .AnyAsync(u => u.TenantSubscriptionId == tenantSubscription.Id, cancellationToken);

        if (hasUsers)
        {
            return Response.Fail("Cannot delete tenant subscription that is assigned to users.");
        }

        context.TenantSubscriptions.Remove(tenantSubscription);
        await context.SaveChangesAsync(cancellationToken);

        return Response.Success("Tenant subscription deleted successfully.");
    }
}
