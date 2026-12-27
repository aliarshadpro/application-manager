using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Queries;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Proxy.Queries;

public class GetProxyRouteQueryHandlerTests
{
    [Fact]
    public async Task Handle_RouteNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new GetProxyRouteQueryHandler(context, new ProxyRouteMapper());

            var response = await handler.Handle(new GetProxyRouteQuery(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Route not found.");
        }
    }

    [Fact]
    public async Task Handle_RouteFound_ReturnsRoute()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var (service, cluster) = await SeedServiceAndClusterAsync(context);

            var route = new Route
            {
                Id = Guid.NewGuid(),
                RouteKey = "route-key",
                ClusterId = cluster.Id,
                MatchPath = "/api/test",
                AllowedMethods = "GET"
            };
            context.Routes.Add(route);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetProxyRouteQueryHandler(context, new ProxyRouteMapper());

            var response = await handler.Handle(new GetProxyRouteQuery(route.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.RouteKey.Should().Be("route-key");
            response.Result.Methods.Should().BeNull();
        }
    }

    private static async Task<(Service Service, Cluster Cluster)> SeedServiceAndClusterAsync(
        ApplicationDbContext context)
    {
        var application = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "Test App" };
        var service = new Service { Id = Guid.NewGuid(), ApplicationId = application.Id, Title = "Test Service" };
        var cluster = new Cluster
        {
            Id = Guid.NewGuid(),
            Name = "Cluster A",
            DestinationAddress = "https://service.local"
        };

        context.Applications.Add(application);
        context.Services.Add(service);
        context.Clusters.Add(cluster);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        return (service, cluster);
    }
}
