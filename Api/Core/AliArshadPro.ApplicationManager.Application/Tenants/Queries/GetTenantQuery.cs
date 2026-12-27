using AliArshadPro.ApplicationManager.Application.Tenants.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Tenants.Queries;

public record GetTenantQuery(Guid Id) : IQuery<Response<TenantDto>>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;
}