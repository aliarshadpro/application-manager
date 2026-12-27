using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Commands;

public record CreateTenantSubscriptionCommand(CreateTenantSubscriptionRequest Request)
    : ICommand<Response<TenantSubscriptionDto>>
{
    public CreateTenantSubscriptionRequest Request
    {
        get => field;
        init => field = value;
    } = Request;
}
