using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Queries;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Proxy.Queries;

public class GetProxyRoutesQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsRoutesOrderedByKey()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var (service, cluster) = await SeedServiceAndClusterAsync(context);

            context.Routes.Add(new Route
            {
                Id = Guid.NewGuid(),
                RouteKey = "b-route",
                ClusterId = cluster.Id,
                MatchPath = "/b",
                AllowedMethods = "GET"
            });
            context.Routes.Add(new Route
            {
                Id = Guid.NewGuid(),
                RouteKey = "a-route",
                ClusterId = cluster.Id,
                MatchPath = "/a",
                AllowedMethods = "GET,POST"
            });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetProxyRoutesQueryHandler(context, new ProxyRouteMapper());

            var response = await handler.Handle(new GetProxyRoutesQuery(), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Select(r => r.RouteKey).Should().ContainInOrder("a-route", "b-route");
            response.Result.First().Methods.Should().BeNull();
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
