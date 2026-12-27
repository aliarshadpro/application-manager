using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Commands;

public class DeleteSubscriptionPlanCommandHandler(ApplicationDbContext context)
    : ICommandHandler<DeleteSubscriptionPlanCommand, Response>
{
    public async Task<Response> Handle(DeleteSubscriptionPlanCommand request, CancellationToken cancellationToken)
    {
        var subscriptionPlan = await context.SubscriptionPlans
            .Include(sp => sp.TenantSubscriptions)
            .FirstOrDefaultAsync(sp => sp.Id == request.Id, cancellationToken);

        if (subscriptionPlan == null)
        {
            return Response.Fail("Subscription plan not found.");
        }

        // Check if plan is assigned to tenant subscriptions
        if (subscriptionPlan.TenantSubscriptions.Any())
        {
            return Response.Fail("Cannot delete subscription plan that is assigned to tenant subscriptions.");
        }

        context.SubscriptionPlans.Remove(subscriptionPlan);
        await context.SaveChangesAsync(cancellationToken);

        return Response.Success("Subscription plan deleted successfully.");
    }
}
