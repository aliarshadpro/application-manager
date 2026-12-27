using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Commands;

public sealed record UpdateProxyClusterCommand(Guid Id, UpdateClusterRequest Request) : ICommand<Response<ClusterDto>>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;

    public UpdateClusterRequest Request
    {
        get => field;
        init => field = value;
    } = Request;
}