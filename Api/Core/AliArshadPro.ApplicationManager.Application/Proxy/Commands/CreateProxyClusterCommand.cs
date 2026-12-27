using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Commands;

public sealed record CreateProxyClusterCommand(CreateClusterRequest Request) : ICommand<Response<ClusterDto>>
{
    public CreateClusterRequest Request
    {
        get => field;
        init => field = value;
    } = Request;
}