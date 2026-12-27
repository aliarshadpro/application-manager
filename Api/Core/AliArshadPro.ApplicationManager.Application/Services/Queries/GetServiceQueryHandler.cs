using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Services.Queries;

public class GetServiceQueryHandler(ApplicationDbContext context, ServiceMapper serviceMapper) : IQueryHandler<GetServiceQuery, Response<ServiceDto>>
{
    public async Task<Response<ServiceDto>> Handle(GetServiceQuery request, CancellationToken cancellationToken)
    {
        var service = await context.Services.AsNoTracking().SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (service == null)
        {
            return Response<ServiceDto>.Fail($"Service with ID {request.Id} not found.");
        }

        var serviceDto = serviceMapper.ServiceToServiceDto(service);
        return Response<ServiceDto>.Success(serviceDto);
    }
}