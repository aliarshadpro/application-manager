using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.Mappings;

[Mapper(UseDeepCloning = true)]
public partial class ProxyRouteMapper
{
    [MapperIgnoreSource(nameof(Route.Cluster))]
    [MapperIgnoreSource(nameof(Route.CreatedDate))]
    [MapperIgnoreSource(nameof(Route.CreatedBy))]
    [MapperIgnoreSource(nameof(Route.ModifiedDate))]
    [MapperIgnoreSource(nameof(Route.ModifiedBy))]
    [MapperIgnoreSource(nameof(Route.AllowedMethods))]
    [MapperIgnoreSource(nameof(Route.IsActive))]
    [MapperIgnoreSource(nameof(Route.IsDeleted))]
    [MapperIgnoreTarget(nameof(ProxyRouteDto.Methods))]
    public partial ProxyRouteDto RouteToRouteDto(Route route);

    [MapperIgnoreTarget(nameof(Route.Cluster))]
    [MapperIgnoreTarget(nameof(Route.CreatedDate))]
    [MapperIgnoreTarget(nameof(Route.CreatedBy))]
    [MapperIgnoreTarget(nameof(Route.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Route.ModifiedBy))]
    [MapperIgnoreTarget(nameof(Route.IsActive))]
    [MapperIgnoreTarget(nameof(Route.IsDeleted))]
    [MapProperty(nameof(ProxyRouteDto.Methods), nameof(Route.AllowedMethods))]
    public partial Route RouteDtoToRoute(ProxyRouteDto routeDto);

    [MapperIgnoreTarget(nameof(Route.Id))]
    [MapperIgnoreTarget(nameof(Route.IsActive))]
    [MapperIgnoreTarget(nameof(Route.IsDeleted))]
    [MapperIgnoreTarget(nameof(Route.Cluster))]
    [MapperIgnoreTarget(nameof(Route.CreatedDate))]
    [MapperIgnoreTarget(nameof(Route.CreatedBy))]
    [MapperIgnoreTarget(nameof(Route.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Route.ModifiedBy))]
    [MapProperty(nameof(CreateProxyRouteRequest.Methods), nameof(Route.AllowedMethods))]
    public partial Route CreateProxyRouteRequestToRoute(CreateProxyRouteRequest createProxyRouteRequest);

    [MapperIgnoreTarget(nameof(Route.Id))]
    [MapperIgnoreTarget(nameof(Route.IsActive))]
    [MapperIgnoreTarget(nameof(Route.IsDeleted))]
    [MapperIgnoreTarget(nameof(Route.Cluster))]
    [MapperIgnoreTarget(nameof(Route.CreatedDate))]
    [MapperIgnoreTarget(nameof(Route.CreatedBy))]
    [MapperIgnoreTarget(nameof(Route.ModifiedDate))]
    [MapperIgnoreTarget(nameof(Route.ModifiedBy))]
    [MapperIgnoreSource(nameof(UpdateProxyRouteRequest.ServiceId))]
    [MapProperty(nameof(UpdateProxyRouteRequest.Methods), nameof(Route.AllowedMethods))]
    public partial Route UpdateProxyRouteRequestToRoute(UpdateProxyRouteRequest updateProxyRouteRequest);

    [UserMapping]
    private string? NormalizeMethods(IReadOnlyList<string> ? methods)
    {
        if (methods is null || methods.Count == 0) return null;
        var normalized = methods
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Select(m => m.Trim().ToUpperInvariant())
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        return normalized.Length == 0 ? null : string.Join(',', normalized);
    }
}