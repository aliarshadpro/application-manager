using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Queries;

public class GetTenantSubscriptionQueryHandler(
    ApplicationDbContext context,
    ITenantService tenantService,
    TenantSubscriptionMapper tenantSubscriptionMapper,
    Mappings.SubscriptionPlanMapper subscriptionPlanMapper)
    : IQueryHandler<GetTenantSubscriptionQuery, Response<TenantSubscriptionDto>>
{
    public async Task<Response<TenantSubscriptionDto>> Handle(GetTenantSubscriptionQuery request, CancellationToken cancellationToken)
    {
        var tenantSubscription = await context.TenantSubscriptions
            .AsNoTracking()
            .Include(ts => ts.SubscriptionPlan)
            .SingleOrDefaultAsync(ts => ts.Id == request.Id && ts.TenantId == tenantService.TenantId, cancellationToken);

        if (tenantSubscription == null)
        {
            return Response<TenantSubscriptionDto>.Fail("Tenant subscription not found.");
        }

        var dto = tenantSubscriptionMapper.TenantSubscriptionToTenantSubscriptionDto(tenantSubscription);
        dto.SubscriptionPlan = subscriptionPlanMapper.SubscriptionPlanToSubscriptionPlanDto(tenantSubscription.SubscriptionPlan);
        var assigned = await context.Users
            .AsNoTracking()
            .CountAsync(u => u.TenantSubscriptionId == tenantSubscription.Id, cancellationToken);
        dto.AssignedSeats = assigned;
        dto.RemainingSeats = tenantSubscription.MaxSeats.HasValue
            ? Math.Max(tenantSubscription.MaxSeats.Value - assigned, 0)
            : null;

        return Response<TenantSubscriptionDto>.Success(dto);
    }
}
