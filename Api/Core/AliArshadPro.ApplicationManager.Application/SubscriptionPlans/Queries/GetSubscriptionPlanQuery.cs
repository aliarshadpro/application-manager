using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Queries;

public record GetSubscriptionPlanQuery(Guid Id) : IQuery<Response<SubscriptionPlanDto>>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;
}