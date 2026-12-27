using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Common.Extensions;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Applications.Queries;

public class GetApplicationsQueryHandler(ApplicationDbContext context, ApplicationMapper applicationMapper)
    : IQueryHandler<GetApplicationsQuery, Response<PagedResponse<ApplicationDto>>>
{
    public async Task<Response<PagedResponse<ApplicationDto>>> Handle(GetApplicationsQuery request, CancellationToken cancellationToken)
    {
        var applications = from s in context.Applications.AsNoTracking() select s;

        if (!string.IsNullOrWhiteSpace(request.PagedRequest.Search))
        {
            applications = applications.Where(s => s.Title.Contains(request.PagedRequest.Search));
        }

        var result = await applications
            .OrderByDescending(s => s.CreatedDate)
            .PageBy(request.PagedRequest.PageNumber, request.PagedRequest.PageSize)
            .ToListAsync(cancellationToken);
        
        var mappedResult = result.Select(applicationMapper.ApplicationToApplicationDto).ToList();
        
        return Response<PagedResponse<ApplicationDto>>.Success(new PagedResponse<ApplicationDto>
        {
            Data = mappedResult,
            TotalRecords = await applications.CountAsync(cancellationToken)
        });
    }
}
