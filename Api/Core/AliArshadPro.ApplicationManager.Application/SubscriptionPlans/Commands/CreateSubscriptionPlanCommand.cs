using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Commands;

public record CreateSubscriptionPlanCommand(CreateSubscriptionPlanRequest Request) : ICommand<Response<SubscriptionPlanDto>>
{
    public CreateSubscriptionPlanRequest Request
    {
        get => field;
        init => field = value;
    } = Request;
}