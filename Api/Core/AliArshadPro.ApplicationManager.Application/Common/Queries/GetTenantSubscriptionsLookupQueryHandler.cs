using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Common.Queries;

public class GetTenantSubscriptionsLookupQueryHandler(ApplicationDbContext context, ITenantService tenantService)
    : IQueryHandler<GetTenantSubscriptionsLookupQuery, Response<List<LookupDto>>>
{
    public async Task<Response<List<LookupDto>>> Handle(GetTenantSubscriptionsLookupQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var tenantId = tenantService.TenantId;

        var subscriptions = await context.TenantSubscriptions
            .AsNoTracking()
            .Where(ts => ts.TenantId == tenantId && ts.IsActive && (ts.ExpiresAt == null || ts.ExpiresAt > now))
            .Select(ts => new
            {
                ts.Id,
                ts.MaxSeats,
                ts.StartsAt,
                ts.ExpiresAt,
                PlanTitle = ts.SubscriptionPlan.Title,
                AssignedCount = context.Users.Count(u => u.TenantSubscriptionId == ts.Id)
            })
            .ToListAsync(cancellationToken);

        var available = subscriptions
            .Where(ts => !ts.MaxSeats.HasValue || ts.AssignedCount < ts.MaxSeats.Value)
            .Select(ts => new LookupDto
            {
                Id = ts.Id,
                Name = ts.PlanTitle,
                Description = ts.MaxSeats.HasValue
                    ? $"Seats: {ts.AssignedCount}/{ts.MaxSeats.Value}"
                    : $"Seats: {ts.AssignedCount}/unlimited",
                IsActive = true
            })
            .OrderBy(ts => ts.Name)
            .ToList();

        return Response<List<LookupDto>>.Success(available);
    }
}
