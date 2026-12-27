using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Common.Queries;

public class GetTenantsLookupQueryHandler(ApplicationDbContext context)
    : IQueryHandler<GetTenantsLookupQuery, Response<List<LookupDto>>>
{
    public async Task<Response<List<LookupDto>>> Handle(GetTenantsLookupQuery request, CancellationToken cancellationToken)
    {
        var tenants = await context.Tenants
            .Where(x => x.IsActive && !x.IsDeleted)
            .Select(x => new LookupDto
            {
                Id = x.Id,
                Name = x.OrganizationName,
                Description = x.Url,
                IsActive = x.IsActive
            })
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return Response<List<LookupDto>>.Success(tenants);
    }
}