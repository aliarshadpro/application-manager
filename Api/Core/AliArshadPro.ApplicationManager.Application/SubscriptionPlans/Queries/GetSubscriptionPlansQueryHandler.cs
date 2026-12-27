using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Common.Extensions;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Queries;

public class GetSubscriptionPlansQueryHandler(ApplicationDbContext context, Mappings.SubscriptionPlanMapper subscriptionPlanMapper)
    : IQueryHandler<GetSubscriptionPlansQuery, Response<PagedResponse<SubscriptionPlanDto>>>
{
    public async Task<Response<PagedResponse<SubscriptionPlanDto>>> Handle(GetSubscriptionPlansQuery request, CancellationToken cancellationToken)
    {
        var subscriptionPlans = from s in context.SubscriptionPlans.AsNoTracking() select s;

        if (!string.IsNullOrWhiteSpace(request.PagedRequest.Search))
        {
            subscriptionPlans = subscriptionPlans.Where(s => s.Title.Contains(request.PagedRequest.Search));
        }

        var result = await subscriptionPlans
            .OrderByDescending(s => s.CreatedDate)
            .PageBy(request.PagedRequest.PageNumber, request.PagedRequest.PageSize)
            .ToListAsync(cancellationToken);

        var mappedResult = result.Select(subscriptionPlanMapper.SubscriptionPlanToSubscriptionPlanDto).ToList();

        return Response<PagedResponse<SubscriptionPlanDto>>.Success(new PagedResponse<SubscriptionPlanDto>
        {
            Data = mappedResult,
            TotalRecords = await subscriptionPlans.CountAsync(cancellationToken)
        });
    }
}
