using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Commands;

public sealed record UpdateProxyRouteCommand(Guid Id, UpdateProxyRouteRequest Request) : ICommand<Response<ProxyRouteDto>>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;

    public UpdateProxyRouteRequest Request
    {
        get => field;
        init => field = value;
    } = Request;
}