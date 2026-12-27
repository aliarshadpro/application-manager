using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Commands;

public sealed record DeleteProxyRouteCommand(Guid Id) : ICommand<Response>
{
    public Guid Id
    {
        get => field;
        init => field = value;
    } = Id;
}