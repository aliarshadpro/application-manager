using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Commands;

public class CreateSubscriptionPlanCommandHandler(ApplicationDbContext context, Mappings.SubscriptionPlanMapper subscriptionPlanMapper)
    : ICommandHandler<CreateSubscriptionPlanCommand, Response<SubscriptionPlanDto>>
{
    public async Task<Response<SubscriptionPlanDto>> Handle(CreateSubscriptionPlanCommand request, CancellationToken cancellationToken)
    {
        var subscriptionPlan = subscriptionPlanMapper.CreateSubscriptionPlanRequestToSubscriptionPlan(request.Request);

        // Add services if provided
        if (request.Request.ServiceIds != null && request.Request.ServiceIds.Any())
        {
            var services = await context.Services
                .Where(s => request.Request.ServiceIds.Contains(s.Id))
                .ToListAsync(cancellationToken);
            subscriptionPlan.Services = services;
        }
        context.SubscriptionPlans.Add(subscriptionPlan);
        await context.SaveChangesAsync(cancellationToken);
        // Load the created subscription plan with its associations
        var createdPlan = await context.SubscriptionPlans
            .Include(sp => sp.Services)
            .Include(sp => sp.TenantSubscriptions)
            .SingleOrDefaultAsync(sp => sp.Id == subscriptionPlan.Id, cancellationToken);
        if (createdPlan == null)
        {
            return Response<SubscriptionPlanDto>.Fail("Subscription plan creation failed.");
        }

        var subscriptionPlanDto = subscriptionPlanMapper.SubscriptionPlanToSubscriptionPlanDto(createdPlan);
        return Response<SubscriptionPlanDto>.Success(subscriptionPlanDto);
    }
}
