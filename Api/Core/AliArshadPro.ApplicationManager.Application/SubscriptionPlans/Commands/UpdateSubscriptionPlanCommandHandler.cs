using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Commands;

public class UpdateSubscriptionPlanCommandHandler(ApplicationDbContext context, Mappings.SubscriptionPlanMapper subscriptionPlanMapper)
    : ICommandHandler<UpdateSubscriptionPlanCommand, Response<SubscriptionPlanDto>>
{
    public async Task<Response<SubscriptionPlanDto>> Handle(UpdateSubscriptionPlanCommand request, CancellationToken cancellationToken)
    {
        var subscriptionPlan = await context.SubscriptionPlans
            .Include(sp => sp.Services)
            .SingleOrDefaultAsync(sp => sp.Id == request.Request.Id, cancellationToken);

        if (subscriptionPlan == null)
        {
            return Response<SubscriptionPlanDto>.Fail("Subscription plan not found.");
        }

        // Update basic properties
        subscriptionPlan.Title = request.Request.Title;

        // Update services
        if (request.Request.ServiceIds != null)
        {
            // Clear existing services
            subscriptionPlan.Services.Clear();

            // Add the selected services
            var services = await context.Services
                .Where(s => request.Request.ServiceIds.Contains(s.Id))
                .ToListAsync(cancellationToken);

            foreach (var service in services)
            {
                subscriptionPlan.Services.Add(service);
            }
        }

        await context.SaveChangesAsync(cancellationToken);

        // Load the updated subscription plan with its associations
        var updatedPlan = await context.SubscriptionPlans
            .Include(sp => sp.Services)
            .Include(sp => sp.TenantSubscriptions)
            .SingleOrDefaultAsync(sp => sp.Id == subscriptionPlan.Id, cancellationToken);

        if (updatedPlan == null)
        {
            return Response<SubscriptionPlanDto>.Fail("Subscription plan update failed.");
        }

        var subscriptionPlanDto = subscriptionPlanMapper.SubscriptionPlanToSubscriptionPlanDto(updatedPlan);
        return Response<SubscriptionPlanDto>.Success(subscriptionPlanDto);
    }
}
