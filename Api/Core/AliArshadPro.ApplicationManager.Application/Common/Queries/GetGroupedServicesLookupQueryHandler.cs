using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Common.Queries;

public class GetGroupedServicesLookupQueryHandler(ApplicationDbContext context)
    : IQueryHandler<GetGroupedServicesLookupQuery, Response<List<GroupedServicesLookupDto>>>
{
    public async Task<Response<List<GroupedServicesLookupDto>>> Handle(GetGroupedServicesLookupQuery request, CancellationToken cancellationToken)
    {
        var groupedServices = await context.Applications
            .AsNoTracking()
            .Where(app => app.IsActive && !app.IsDeleted && app.Services.Any() && app.Title.ToLower() != "manager")
            .Select(app => new GroupedServicesLookupDto
            {
                ApplicationId = app.Id,
                ApplicationName = app.Title,
                ApplicationIsActive = app.IsActive,
                ApplicationCreatedDate = app.CreatedDate,
                Services = app.Services
                    .Where(s => s.IsActive && !s.IsDeleted && s.Title.ToLower() != "manager")
                    .Select(service => new ServiceLookupDto
                    {
                        Id = service.Id,
                        Name = service.Title,
                        IsActive = service.IsActive,
                        CreatedDate = service.CreatedDate,
                        CreatedBy = service.CreatedBy,
                        PermissionsCount = service.Permissions
                            .Count(p => p.IsActive && !p.IsDeleted),
                        SubscriptionPlansCount = service.SubscriptionPlans
                            .Count(sp => sp.IsActive && !sp.IsDeleted)
                    })
                    .OrderBy(s => s.Name)
                    .ToList()
            })
            .OrderBy(app => app.ApplicationName)
            .ToListAsync(cancellationToken);

        return Response<List<GroupedServicesLookupDto>>.Success(groupedServices);
    }
}