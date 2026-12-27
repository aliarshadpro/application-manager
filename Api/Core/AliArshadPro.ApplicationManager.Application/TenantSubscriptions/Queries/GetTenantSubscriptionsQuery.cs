using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Queries;

public record GetTenantSubscriptionsQuery(Request PagedRequest)
    : IQuery<Response<PagedResponse<TenantSubscriptionDto>>>
{
    public Request PagedRequest
    {
        get => field;
        init => field = value;
    } = PagedRequest;
}
