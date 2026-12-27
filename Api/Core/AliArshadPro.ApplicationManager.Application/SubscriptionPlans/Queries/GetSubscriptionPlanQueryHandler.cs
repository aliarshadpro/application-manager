using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Queries;

public class GetSubscriptionPlanQueryHandler(ApplicationDbContext context, Mappings.SubscriptionPlanMapper subscriptionPlanMapper, ServiceMapper serviceMapper)
    : IQueryHandler<GetSubscriptionPlanQuery, Response<SubscriptionPlanDto>>
{
    public async Task<Response<SubscriptionPlanDto>> Handle(GetSubscriptionPlanQuery request, CancellationToken cancellationToken)
    {
        var subscriptionPlan = await context.SubscriptionPlans
            .Include(sp => sp.Services)
            .Include(sp => sp.TenantSubscriptions)
            .SingleOrDefaultAsync(sp => sp.Id == request.Id, cancellationToken);

        if (subscriptionPlan == null)
        {
            return Response<SubscriptionPlanDto>.Fail("Subscription plan not found.");
        }

        var subscriptionPlanDto = subscriptionPlanMapper.SubscriptionPlanToSubscriptionPlanDto(subscriptionPlan);
        subscriptionPlanDto.Services = subscriptionPlan.Services
            .Select(serviceMapper.ServiceToServiceDto)
            .ToHashSet();

        return Response<SubscriptionPlanDto>.Success(subscriptionPlanDto);
    }
}
