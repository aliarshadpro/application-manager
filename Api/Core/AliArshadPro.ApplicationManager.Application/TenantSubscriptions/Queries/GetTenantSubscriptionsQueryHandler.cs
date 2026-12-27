using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;
using AliArshadPro.ApplicationManager.Common.Extensions;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Queries;

public class GetTenantSubscriptionsQueryHandler(
    ApplicationDbContext context,
    ITenantService tenantService,
    TenantSubscriptionMapper tenantSubscriptionMapper,
    Mappings.SubscriptionPlanMapper subscriptionPlanMapper)
    : IQueryHandler<GetTenantSubscriptionsQuery, Response<PagedResponse<TenantSubscriptionDto>>>
{
    public async Task<Response<PagedResponse<TenantSubscriptionDto>>> Handle(GetTenantSubscriptionsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = tenantService.TenantId;
        var query = context.TenantSubscriptions
            .AsNoTracking()
            .Include(ts => ts.SubscriptionPlan)
            .Where(ts => ts.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(request.PagedRequest.Search))
        {
            var search = request.PagedRequest.Search;
            query = query.Where(ts => ts.SubscriptionPlan.Title.Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var result = await query
            .OrderByDescending(ts => ts.CreatedDate)
            .PageBy(request.PagedRequest.PageNumber, request.PagedRequest.PageSize)
            .ToListAsync(cancellationToken);

        var subscriptionIds = result.Select(ts => ts.Id).ToList();
        var assignedCounts = await context.Users
            .AsNoTracking()
            .Where(u => u.TenantSubscriptionId.HasValue && subscriptionIds.Contains(u.TenantSubscriptionId.Value))
            .GroupBy(u => u.TenantSubscriptionId)
            .Select(g => new { SubscriptionId = g.Key!.Value, Count = g.Count() })
            .ToDictionaryAsync(x => x.SubscriptionId, x => x.Count, cancellationToken);

        var mapped = result.Select(ts =>
        {
            var dto = tenantSubscriptionMapper.TenantSubscriptionToTenantSubscriptionDto(ts);
            dto.SubscriptionPlan = subscriptionPlanMapper.SubscriptionPlanToSubscriptionPlanDto(ts.SubscriptionPlan);
            var assigned = assignedCounts.TryGetValue(ts.Id, out var count) ? count : 0;
            dto.AssignedSeats = assigned;
            dto.RemainingSeats = ts.MaxSeats.HasValue ? Math.Max(ts.MaxSeats.Value - assigned, 0) : null;
            return dto;
        }).ToList();

        return Response<PagedResponse<TenantSubscriptionDto>>.Success(new PagedResponse<TenantSubscriptionDto>
        {
            Data = mapped,
            TotalRecords = totalCount
        });
    }
}
