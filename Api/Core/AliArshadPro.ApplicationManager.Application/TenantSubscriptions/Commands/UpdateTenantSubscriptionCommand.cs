using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Commands;

public record UpdateTenantSubscriptionCommand(UpdateTenantSubscriptionRequest Request)
    : ICommand<Response<TenantSubscriptionDto>>
{
    public UpdateTenantSubscriptionRequest Request
    {
        get => field;
        init => field = value;
    } = Request;
}
