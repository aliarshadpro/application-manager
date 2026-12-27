using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Queries;

public record GetSubscriptionPlansQuery(Request PagedRequest) : IQuery<Response<PagedResponse<SubscriptionPlanDto>>>
{
    public Request PagedRequest
    {
        get => field;
        init => field = value;
    } = PagedRequest;
}