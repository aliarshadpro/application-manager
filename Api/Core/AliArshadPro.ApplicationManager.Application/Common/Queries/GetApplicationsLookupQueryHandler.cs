using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Common.Queries;

public class GetApplicationsLookupQueryHandler(ApplicationDbContext context)
    : IQueryHandler<GetApplicationsLookupQuery, Response<List<LookupDto>>>
{
    public async Task<Response<List<LookupDto>>> Handle(GetApplicationsLookupQuery request, CancellationToken cancellationToken)
    {
        var applications = await context.Applications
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

        return Response<List<LookupDto>>.Success(applications);
    }
}