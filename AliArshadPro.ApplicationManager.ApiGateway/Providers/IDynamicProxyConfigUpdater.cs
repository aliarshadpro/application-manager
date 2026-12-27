namespace AliArshadPro.ApplicationManager.ApiGateway.Providers;

public interface IDynamicProxyConfigUpdater
{
    void Update(IReadOnlyList<RouteConfig> routes, IReadOnlyList<ClusterConfig> clusters);
}