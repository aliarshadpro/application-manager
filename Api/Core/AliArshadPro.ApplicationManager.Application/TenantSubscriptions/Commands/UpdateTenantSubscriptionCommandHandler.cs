using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Commands;

public class UpdateTenantSubscriptionCommandHandler(
    ApplicationDbContext context,
    ITenantService tenantService,
    TenantSubscriptionMapper tenantSubscriptionMapper,
    Mappings.SubscriptionPlanMapper subscriptionPlanMapper)
    : ICommandHandler<UpdateTenantSubscriptionCommand, Response<TenantSubscriptionDto>>
{
    public async Task<Response<TenantSubscriptionDto>> Handle(UpdateTenantSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var tenantId = tenantService.TenantId;
        var tenantSubscription = await context.TenantSubscriptions
            .Include(ts => ts.SubscriptionPlan)
            .SingleOrDefaultAsync(ts => ts.Id == request.Request.Id && ts.TenantId == tenantId, cancellationToken);

        if (tenantSubscription == null)
        {
            return Response<TenantSubscriptionDto>.Fail("Tenant subscription not found.");
        }

        if (request.Request.MaxSeats.HasValue && request.Request.MaxSeats <= 0)
        {
            return Response<TenantSubscriptionDto>.Fail("Max seats must be greater than zero when provided.");
        }

        var startsAt = request.Request.StartsAt ?? tenantSubscription.StartsAt;
        var expiresAt = request.Request.ExpiresAt;
        if (expiresAt.HasValue && expiresAt <= startsAt)
        {
            return Response<TenantSubscriptionDto>.Fail("Expiration date must be after the start date.");
        }

        if (request.Request.MaxSeats.HasValue)
        {
            var assignedCount = await context.Users
                .CountAsync(u => u.TenantSubscriptionId == tenantSubscription.Id, cancellationToken);

            if (assignedCount > request.Request.MaxSeats.Value)
            {
                return Response<TenantSubscriptionDto>.Fail("Max seats cannot be lower than current assignments.");
            }
        }

        if (request.Request.StartsAt.HasValue)
        {
            tenantSubscription.StartsAt = request.Request.StartsAt.Value;
        }

        tenantSubscription.ExpiresAt = request.Request.ExpiresAt;
        tenantSubscription.MaxSeats = request.Request.MaxSeats;

        await context.SaveChangesAsync(cancellationToken);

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
