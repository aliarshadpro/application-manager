using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Queries;

public sealed class GetProxyRouteQueryHandler(ApplicationDbContext db, ProxyRouteMapper proxyRouteMapper)
    : IQueryHandler<GetProxyRouteQuery, Response<ProxyRouteDto>>
{
    public async Task<Response<ProxyRouteDto>> Handle(GetProxyRouteQuery request, CancellationToken cancellationToken)
    {
        var route = await db.Routes.AsNoTracking().SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (route is null) return Response<ProxyRouteDto>.Fail("Route not found.");
        //var dto = new ProxyRouteDto
        //{
        //    Id = r.Id,
        //    RouteKey = r.RouteKey,
        //    ServiceId = r.ServiceId,
        //    ClusterId = r.ClusterId,
        //    MatchPath = r.MatchPath,
        //    Methods = string.IsNullOrWhiteSpace(r.AllowedMethods)
        //        ? null
        //        : r.AllowedMethods.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
        //    PathPrefixToRemove = r.PathPrefixToRemove,
        //    Order = r.Order,
        //    IsPublished = r.IsPublished
        //};

        return Response<ProxyRouteDto>.Success(proxyRouteMapper.RouteToRouteDto(route));
    }
}