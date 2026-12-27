using AliArshadPro.ApplicationManager.ApiGateway.Providers;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.ApiGateway.Services;

public sealed class DatabaseProxyConfigSynchronizer(
    IServiceScopeFactory scopeFactory,
    IDynamicProxyConfigUpdater proxyUpdater,
    IOpenApiAggregationService openApiAggregationService,
    ILogger<DatabaseProxyConfigSynchronizer> logger)
    : IProxyConfigSynchronizer
{
    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var routeEntities = await dbContext.Routes
            .AsNoTracking()
            .Include(r => r.Cluster)
            .Where(r => r.IsActive && !r.IsDeleted && r.IsPublished)
            .Where(r => r.Cluster.IsActive && !r.Cluster.IsDeleted)
            .OrderBy(r => r.Order)
            .ThenBy(r => r.RouteKey)
            .ToListAsync(cancellationToken);

        if (routeEntities.Count == 0)
        {
            proxyUpdater.Update(Array.Empty<RouteConfig>(), Array.Empty<ClusterConfig>());
            logger.LogInformation("No routes found for proxy configuration");
            return;
        }

        var clusterSnapshots = routeEntities
            .Select(r => r.Cluster)
            .DistinctBy(c => c.Id)
            .Select(cluster => new ClusterSnapshot(cluster.Id, cluster.Name, cluster.DestinationAddress))
            .ToDictionary(c => c.ClusterId, c => c);

        var clusterKeys = new Dictionary<Guid, string>();
        var clusterConfigs = new List<ClusterConfig>();

        foreach (var snapshot in clusterSnapshots.Values)
        {
            var key = !string.IsNullOrWhiteSpace(snapshot.Name)
                ? snapshot.Name
                : $"cluster-{snapshot.ClusterId:N}";
            clusterKeys[snapshot.ClusterId] = key;

            var destinations = new Dictionary<string, DestinationConfig>(StringComparer.OrdinalIgnoreCase)
            {
                ["default"] = new DestinationConfig
                {
                    Address = snapshot.DestinationAddress
                }
            };

            clusterConfigs.Add(new ClusterConfig
            {
                ClusterId = key,
                Destinations = destinations
            });
        }

        var routeConfigs = new List<RouteConfig>();

        foreach (var route in routeEntities)
        {
            var clusterKey = clusterKeys[route.ClusterId];
            var methods = string.IsNullOrWhiteSpace(route.AllowedMethods)
                ? null
                : route.AllowedMethods.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            // Strip Content-Length from every proxied response so Kestrel never enforces a
            // byte-count promise that a buggy upstream may not fulfil. YARP falls back to
            // chunked transfer encoding (HTTP/1.1) or stream framing (HTTP/2) instead.
            var transforms = new List<IReadOnlyDictionary<string, string>>
            {
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["ResponseHeaderRemove"] = "Content-Length"
                }
            };

            if (!string.IsNullOrWhiteSpace(route.PathPrefixToRemove))
            {
                transforms.Add(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["PathRemovePrefix"] = route.PathPrefixToRemove
                });
            }
            else
            {
                // Heuristic: if the route matches "/prefix/{**catch-all}", remove the prefix when forwarding.
                // This mirrors the static config behavior that strips the external prefix from upstream paths.
                const string catchAllSuffix = "/{**catch-all}";
                if (!string.IsNullOrWhiteSpace(route.MatchPath) && route.MatchPath.EndsWith(catchAllSuffix, StringComparison.Ordinal))
                {
                    var inferredPrefix = route.MatchPath[..^catchAllSuffix.Length];
                    if (!string.IsNullOrWhiteSpace(inferredPrefix) && inferredPrefix != "/")
                    {
                        transforms.Add(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["PathRemovePrefix"] = inferredPrefix
                        });
                    }
                }
            }

            var routeConfig = new RouteConfig
            {
                RouteId = string.IsNullOrWhiteSpace(route.RouteKey) ? $"route-{route.Id:N}" : route.RouteKey,
                ClusterId = clusterKey,
                Match = new RouteMatch
                {
                    Path = route.MatchPath,
                    Methods = methods
                },
                Order = route.Order,
                Transforms = transforms
            };

            routeConfigs.Add(routeConfig);
        }

        proxyUpdater.Update(routeConfigs, clusterConfigs);

        logger.LogInformation("Loaded {RouteCount} route(s) across {ClusterCount} cluster(s) into YARP", routeConfigs.Count, clusterConfigs.Count);

        // Refresh OpenAPI aggregation after proxy configuration update
        logger.LogInformation("Triggering OpenAPI document aggregation refresh");
        await openApiAggregationService.RefreshAsync(cancellationToken);
    }

    private sealed record ClusterSnapshot(
        Guid ClusterId,
        string? Name,
        string DestinationAddress);
}
