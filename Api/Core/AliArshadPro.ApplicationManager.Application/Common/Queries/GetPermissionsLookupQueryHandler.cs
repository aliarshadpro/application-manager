using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Common.Queries;

public class GetPermissionsLookupQueryHandler(ApplicationDbContext context)
    : IQueryHandler<GetPermissionsLookupQuery, Response<List<LookupDto>>>
{
    public async Task<Response<List<LookupDto>>> Handle(GetPermissionsLookupQuery request, CancellationToken cancellationToken)
    {
        var query = context.Permissions
            .AsNoTracking()
            .Include(x => x.Service)
            .Where(x => x.IsActive && !x.IsDeleted);

        if (request.ServiceId.HasValue)
        {
            query = query.Where(x => x.ServiceId == request.ServiceId.Value);
        }

        var permissions = await query
            .Select(x => new LookupDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Value,
                IsActive = x.IsActive
            })
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return Response<List<LookupDto>>.Success(permissions);
    }
}