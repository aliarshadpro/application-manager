using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Applications.Queries;

public class GetApplicationQueryHandler(ApplicationDbContext context, ApplicationMapper applicationMapper, ServiceMapper serviceMapper, PermissionMapper permissionMapper)
    : IQueryHandler<GetApplicationQuery, Response<ApplicationDto>>
{
    public async Task<Response<ApplicationDto>> Handle(GetApplicationQuery request, CancellationToken cancellationToken)
    {
        var application = await context.Applications
            .AsNoTracking()
            .Include(app => app.Services)
            .ThenInclude(serv => serv.Permissions)
            .SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (application is null)
        {
            return Response<ApplicationDto>.Fail("Application not found");
        }

        var applicationDto = applicationMapper.ApplicationToApplicationDto(application);

        // assume ApplicationToApplicationDto does NOT already map Services
        applicationDto.Services = application.Services
            .Select(MapServiceWithPermissions)
            .ToList();

        return Response<ApplicationDto>.Success(applicationDto);
    }

    private ServiceDto MapServiceWithPermissions(Service service)
    {
        var serviceDto = serviceMapper.ServiceToServiceDto(service);

        serviceDto.Permissions = service.Permissions
            .Select(permissionMapper.PermissionToPermissionDto)
            .ToList();

        return serviceDto;
    }
}