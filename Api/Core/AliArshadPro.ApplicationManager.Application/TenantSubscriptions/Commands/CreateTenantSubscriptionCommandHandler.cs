using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Commands;

public class CreateTenantSubscriptionCommandHandler(
    ApplicationDbContext context,
    ITenantService tenantService,
    TenantSubscriptionMapper tenantSubscriptionMapper,
    Mappings.SubscriptionPlanMapper subscriptionPlanMapper)
    : ICommandHandler<CreateTenantSubscriptionCommand, Response<TenantSubscriptionDto>>
{
    public async Task<Response<TenantSubscriptionDto>> Handle(CreateTenantSubscriptionCommand request, CancellationToken cancellationToken)
    {
        if (request.Request.SubscriptionPlanId == Guid.Empty)
        {
            return Response<TenantSubscriptionDto>.Fail("Subscription plan ID is required.");
        }

        var planExists = await context.SubscriptionPlans
            .AnyAsync(sp => sp.Id == request.Request.SubscriptionPlanId, cancellationToken);

        if (!planExists)
        {
            return Response<TenantSubscriptionDto>.Fail("Subscription plan not found.");
        }

        var tenantId = tenantService.TenantId;
        var existing = await context.TenantSubscriptions
            .AnyAsync(ts => ts.TenantId == tenantId && ts.SubscriptionPlanId == request.Request.SubscriptionPlanId, cancellationToken);

        if (existing)
        {
            return Response<TenantSubscriptionDto>.Fail("Tenant already has a subscription for this plan.");
        }

        if (request.Request.MaxSeats.HasValue && request.Request.MaxSeats <= 0)
        {
            return Response<TenantSubscriptionDto>.Fail("Max seats must be greater than zero when provided.");
        }

        var startsAt = request.Request.StartsAt ?? DateTime.UtcNow;
        if (request.Request.ExpiresAt.HasValue && request.Request.ExpiresAt <= startsAt)
        {
            return Response<TenantSubscriptionDto>.Fail("Expiration date must be after the start date.");
        }

        var tenantSubscription = new TenantSubscription
        {
            TenantId = tenantId,
            SubscriptionPlanId = request.Request.SubscriptionPlanId,
            StartsAt = startsAt,
            ExpiresAt = request.Request.ExpiresAt,
            MaxSeats = request.Request.MaxSeats
        };

        context.TenantSubscriptions.Add(tenantSubscription);
        await context.SaveChangesAsync(cancellationToken);

        var created = await context.TenantSubscriptions
            .Include(ts => ts.SubscriptionPlan)
            .AsNoTracking()
            .SingleOrDefaultAsync(ts => ts.Id == tenantSubscription.Id, cancellationToken);

        if (created == null)
        {
            return Response<TenantSubscriptionDto>.Fail("Failed to create tenant subscription.");
        }

        var dto = tenantSubscriptionMapper.TenantSubscriptionToTenantSubscriptionDto(created);
        dto.SubscriptionPlan = subscriptionPlanMapper.SubscriptionPlanToSubscriptionPlanDto(created.SubscriptionPlan);
        dto.AssignedSeats = 0;
        dto.RemainingSeats = created.MaxSeats;

        return Response<TenantSubscriptionDto>.Success(dto);
    }
}
