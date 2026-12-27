using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Commands;

public sealed class CreateProxyRouteCommandHandler(ApplicationDbContext db, ProxyRouteMapper proxyRouteMapper)
    : ICommandHandler<CreateProxyRouteCommand, Response<ProxyRouteDto>>
{
    public async Task<Response<ProxyRouteDto>> Handle(CreateProxyRouteCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Request.RouteKey))
            return Response<ProxyRouteDto>.Fail("Route key is required.");

        var trimmedKey = request.Request.RouteKey.Trim();
        if (await db.Routes.AnyAsync(r => r.RouteKey == trimmedKey, cancellationToken))
            return Response<ProxyRouteDto>.Fail($"Route with key '{trimmedKey}' already exists.");

        if (!await db.Clusters.AnyAsync(c => c.Id == request.Request.ClusterId, cancellationToken))
            return Response<ProxyRouteDto>.Fail($"Cluster '{request.Request.ClusterId}' was not found.");

        var entity = proxyRouteMapper.CreateProxyRouteRequestToRoute(request.Request);

        db.Routes.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return Response<ProxyRouteDto>.Success(proxyRouteMapper.RouteToRouteDto(entity));
    }
}
