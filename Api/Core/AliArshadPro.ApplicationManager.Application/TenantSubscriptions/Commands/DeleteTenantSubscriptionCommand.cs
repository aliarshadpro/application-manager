using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Commands;

public record DeleteTenantSubscriptionCommand(Guid Id) : ICommand<Response>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;
}
