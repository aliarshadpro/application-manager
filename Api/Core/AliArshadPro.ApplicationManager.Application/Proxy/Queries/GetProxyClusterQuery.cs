using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Queries;

public sealed record GetProxyClusterQuery(Guid Id) : IQuery<Response<ClusterDto>>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;
}