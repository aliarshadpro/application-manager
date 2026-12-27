using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Common.Queries;

public sealed class GetGroupedPermissionsLookupQueryHandler(ApplicationDbContext context)
    : IQueryHandler<GetGroupedPermissionsLookupQuery, Response<List<GroupedPermissionsLookupDto>>>
{
    public async Task<Response<List<GroupedPermissionsLookupDto>>> Handle(
        GetGroupedPermissionsLookupQuery request,
        CancellationToken cancellationToken)
    {
        // Load data from database with necessary includes
        var applications = await context.Applications
            .AsNoTracking()
            .Include(app => app.Services.Where(svc => svc.IsActive && !svc.IsDeleted))
            .ThenInclude(svc => svc.Permissions.Where(perm => perm.IsActive && !perm.IsDeleted))
            .Where(app => app.IsActive && !app.IsDeleted)
            .OrderBy(app => app.Title)
            .ToListAsync(cancellationToken);

        // Perform client-side mapping and filtering
        var groupedPermissions = applications
            .Select(app => new GroupedPermissionsLookupDto
            {
                ApplicationId = app.Id,
                ApplicationName = app.Title,
                Services = MapServices(app.Services, request.ShouldIncludeManager)
            })
            .Where(app => app.Services.Any())
            .ToList();

        return Response<List<GroupedPermissionsLookupDto>>.Success(groupedPermissions);
    }

    private static List<ServicePermissionsDto> MapServices(
        ICollection<Service> services,
        bool shouldIncludeManager)
    {
        return services
            .Where(svc => IsServiceValid(svc, shouldIncludeManager))
            .OrderBy(svc => svc.Title)
            .Select(svc => new ServicePermissionsDto
            {
                ServiceId = svc.Id,
                ServiceName = svc.Title,
                Permissions = MapPermissions(svc.Permissions)
            })
            .ToList();
    }

    private static List<PermissionLookupDto> MapPermissions(ICollection<Permission> permissions)
    {
        return permissions
            .Where(perm => perm is { IsActive: true, IsDeleted: false })
            .OrderBy(perm => perm.Name)
            .Select(perm => new PermissionLookupDto
            {
                Id = perm.Id,
                Name = perm.Name,
                Value = perm.Value,
                ApiEndpoint = perm.ApiEndpoint,
                HttpVerb = (int)perm.HttpVerb,
                IsActive = perm.IsActive
            })
            .ToList();
    }

    private static bool IsServiceValid(Service service, bool shouldIncludeManager)
    {
        return service is { IsActive: true, IsDeleted: false } &&
               service.Permissions.Any(perm => perm is { IsActive: true, IsDeleted: false }) &&
               (shouldIncludeManager
                   ? string.Equals(service.Title, "AliArshadPro.ApplicationManager", StringComparison.OrdinalIgnoreCase)
                   : !string.Equals(service.Title, "AliArshadPro.ApplicationManager", StringComparison.OrdinalIgnoreCase));
    }
}