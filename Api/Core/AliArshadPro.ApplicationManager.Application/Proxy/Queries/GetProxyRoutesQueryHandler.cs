using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Queries;

public sealed class GetProxyRoutesQueryHandler(ApplicationDbContext db, ProxyRouteMapper proxyRouteMapper)
    : IQueryHandler<GetProxyRoutesQuery, Response<List<ProxyRouteDto>>>
{
    public async Task<Response<List<ProxyRouteDto>>> Handle(GetProxyRoutesQuery request, CancellationToken cancellationToken)
    {
        var routes = await db.Routes.AsNoTracking().OrderBy(r => r.RouteKey).ToListAsync(cancellationToken);
        var proxyRoutes = routes.Select(proxyRouteMapper.RouteToRouteDto).ToList();

        return Response<List<ProxyRouteDto>>.Success(proxyRoutes);
    }
}