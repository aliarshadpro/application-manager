using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Common.Extensions;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Services.Queries;

public class GetServicesQueryHandler(ApplicationDbContext context, ServiceMapper serviceMapper)
    : IQueryHandler<GetServicesQuery, Response<PagedResponse<ServiceDto>>>
{
    public async Task<Response<PagedResponse<ServiceDto>>> Handle(GetServicesQuery request, CancellationToken cancellationToken)
    {
        var services = from s in context.Services.AsNoTracking() select s;

        if (!string.IsNullOrWhiteSpace(request.PagedRequest.Search))
        {
            services = services.Where(s => s.Title.Contains(request.PagedRequest.Search));
        }

        var result = await services
            .OrderByDescending(s => s.CreatedDate)
            .PageBy(request.PagedRequest.PageNumber, request.PagedRequest.PageSize)
            .ToListAsync(cancellationToken);
        var mappedResult = result.Select(serviceMapper.ServiceToServiceDto).ToList();
        return Response<PagedResponse<ServiceDto>>.Success(new PagedResponse<ServiceDto>
        {
            Data = mappedResult,
            TotalRecords = await services.CountAsync(cancellationToken)
        });
    }
}
