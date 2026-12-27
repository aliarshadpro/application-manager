using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Commands;

public sealed record CreateProxyRouteCommand(CreateProxyRouteRequest Request) : ICommand<Response<ProxyRouteDto>>
{
    public CreateProxyRouteRequest Request
    {
        get => field;
        init => field = value;
    } = Request;
}