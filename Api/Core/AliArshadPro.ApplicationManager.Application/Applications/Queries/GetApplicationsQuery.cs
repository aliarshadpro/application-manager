using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Applications.Queries;

public record GetApplicationsQuery(Request PagedRequest) : IQuery<Response<PagedResponse<ApplicationDto>>>
{
    public Request PagedRequest
    {
        get => field;
        init => field = value;
    } = PagedRequest;
}