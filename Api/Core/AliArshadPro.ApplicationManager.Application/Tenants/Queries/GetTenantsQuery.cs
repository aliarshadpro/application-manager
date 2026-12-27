using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Tenants.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Tenants.Queries;

public record GetTenantsQuery(Request PagedRequest) : IQuery<Response<PagedResponse<TenantDto>>>
{
    public Request PagedRequest
    {
        get => field;
        init => field = value;
    } = PagedRequest;
}