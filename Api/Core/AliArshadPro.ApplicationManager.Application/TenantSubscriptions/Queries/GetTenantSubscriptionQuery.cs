using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Queries;

public record GetTenantSubscriptionQuery(Guid Id)
    : IQuery<Response<TenantSubscriptionDto>>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;
}
