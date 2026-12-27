namespace AliArshadPro.ApplicationManager.ApiGateway.Providers;

public static class YarpConfigBuilder
{
    public static (IReadOnlyList<RouteConfig> routes, IReadOnlyList<ClusterConfig> clusters) BuildFrom(params IConfigurationSection[] sections)
    {
        var routes = new List<RouteConfig>();
        var clusters = new List<ClusterConfig>();

        foreach (var section in sections)
        {
            if (section == null) continue;

            var routesSection = section.GetSection("Routes");
            foreach (var routeSection in routesSection.GetChildren())
            {
                var routeId = routeSection.Key;
                var clusterId = routeSection.GetValue<string>("ClusterId");
                var matchPath = routeSection.GetSection("Match").GetValue<string>("Path");

                var transformsList = new List<IReadOnlyDictionary<string, string>>();
                var transformsSection = routeSection.GetSection("Transforms");
                foreach (var transform in transformsSection.GetChildren())
                {
                    var dict = new Dictionary<string, string>();
                    foreach (var kv in transform.GetChildren())
                    {
                        dict[kv.Key] = kv.Value ?? string.Empty;
                    }
                    if (dict.Count > 0)
                    {
                        transformsList.Add(dict);
                    }
                }

                var route = new RouteConfig()
                {
                    RouteId = routeId,
                    ClusterId = clusterId,
                    Match = new RouteMatch() { Path = matchPath },
                    Transforms = transformsList
                };
                routes.Add(route);
            }

            var clustersSection = section.GetSection("Clusters");
            foreach (var clusterSection in clustersSection.GetChildren())
            {
                var clusterId = clusterSection.Key;
                var destinations = new Dictionary<string, DestinationConfig>(StringComparer.OrdinalIgnoreCase);
                var destinationsSection = clusterSection.GetSection("Destinations");
                foreach (var dest in destinationsSection.GetChildren())
                {
                    var address = dest.GetValue<string>("Address");
                    if (string.IsNullOrWhiteSpace(address)) continue;
                    destinations[dest.Key] = new DestinationConfig() { Address = address };
                }

                var cluster = new ClusterConfig()
                {
                    ClusterId = clusterId,
                    Destinations = destinations
                };
                clusters.Add(cluster);
            }
        }

        return (routes, clusters);
    }
}

