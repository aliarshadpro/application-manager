using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Common.Queries;

public class GetServicesLookupQueryHandler(ApplicationDbContext context)
    : IQueryHandler<GetServicesLookupQuery, Response<List<LookupDto>>>
{
    public async Task<Response<List<LookupDto>>> Handle(GetServicesLookupQuery request, CancellationToken cancellationToken)
    {
        var query = context.Services
            .Where(x => x.IsActive && !x.IsDeleted);

        if (request.ApplicationId.HasValue)
        {
            query = query.Where(x => x.ApplicationId == request.ApplicationId.Value);
        }

        var services = await query
            .Select(x => new LookupDto
            {
                Id = x.Id,
                Name = x.Title,
                Description = null,
                IsActive = x.IsActive
            })
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return Response<List<LookupDto>>.Success(services);
    }
}