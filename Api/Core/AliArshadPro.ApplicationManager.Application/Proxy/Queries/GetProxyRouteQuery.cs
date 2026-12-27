using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Queries;

public sealed record GetProxyRouteQuery(Guid Id) : IQuery<Response<ProxyRouteDto>>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;
}