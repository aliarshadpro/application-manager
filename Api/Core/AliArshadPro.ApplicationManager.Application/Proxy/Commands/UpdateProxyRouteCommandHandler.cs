using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Commands;

public sealed class UpdateProxyRouteCommandHandler(ApplicationDbContext db, ProxyRouteMapper proxyRouteMapper)
    : ICommandHandler<UpdateProxyRouteCommand, Response<ProxyRouteDto>>
{
    public async Task<Response<ProxyRouteDto>> Handle(UpdateProxyRouteCommand request, CancellationToken cancellationToken)
    {
        var entity = await db.Routes.SingleOrDefaultAsync(r => r.Id == request.Id, cancellationToken);
        if (entity is null) return Response<ProxyRouteDto>.Fail("Not found");

        //entity.RouteKey = key;
        //entity.ClusterId = request.Request.ClusterId;
        //entity.MatchPath = request.Request.MatchPath.Trim();
        //entity.AllowedMethods = RouteCommandHelpers.NormalizeMethods(request.Request.Methods);
        //entity.PathPrefixToRemove = string.IsNullOrWhiteSpace(request.Request.PathPrefixToRemove)
        //    ? null
        //    : request.Request.PathPrefixToRemove.Trim();
        //entity.Order = request.Request.Order;
        //entity.IsPublished = request.Request.IsPublished;
        //entity.IsActive = true;
        //entity.IsDeleted = false;

        entity = proxyRouteMapper.UpdateProxyRouteRequestToRoute(request.Request);

        await db.SaveChangesAsync(cancellationToken);
        return Response<ProxyRouteDto>.Success(proxyRouteMapper.RouteToRouteDto(entity));
    }
}