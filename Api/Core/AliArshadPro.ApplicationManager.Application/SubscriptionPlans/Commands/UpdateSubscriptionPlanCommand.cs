using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Commands;

public record UpdateSubscriptionPlanCommand(UpdateSubscriptionPlanRequest Request) : ICommand<Response<SubscriptionPlanDto>>
{
    public UpdateSubscriptionPlanRequest Request
    {
        get => field;
        init => field = value;
    } = Request;
}