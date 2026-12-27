using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Common.Queries;

public class GetSubscriptionPlansLookupQueryHandler(ApplicationDbContext context)
    : IQueryHandler<GetSubscriptionPlansLookupQuery, Response<List<LookupDto>>>
{
    public async Task<Response<List<LookupDto>>> Handle(GetSubscriptionPlansLookupQuery request, CancellationToken cancellationToken)
    {
        var subscriptionPlans = await context.SubscriptionPlans
            .Where(x => x.IsActive && !x.IsDeleted)
            .Select(x => new LookupDto
            {
                Id = x.Id,
                Name = x.Title,
                Description = null,
                IsActive = x.IsActive
            })
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return Response<List<LookupDto>>.Success(subscriptionPlans);
    }
}