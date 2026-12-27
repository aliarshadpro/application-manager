using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Commands;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Proxy.Commands;

public class CreateProxyRouteCommandHandlerTests
{
    [Fact]
    public async Task Handle_ValidRequest_PersistsRoute()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var cluster = await SeedClusterAsync(context);

            var request = new CreateProxyRouteRequest
            {
                RouteKey = "  route-key  ",
                ClusterId = cluster.Id,
                MatchPath = " /api/test ",
                Methods = new[] { " get ", "POST", "GET", " " },
                PathPrefixToRemove = "  /api  ",
                Order = 2,
                IsPublished = false
            };

            var handler = new CreateProxyRouteCommandHandler(context, new ProxyRouteMapper());

            var response = await handler.Handle(new CreateProxyRouteCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.RouteKey.Should().Be("  route-key  ");
            response.Result.MatchPath.Should().Be(" /api/test ");
            response.Result.Methods.Should().BeNull();
            response.Result.PathPrefixToRemove.Should().Be("/api");

            context.Routes.Should().ContainSingle(r => r.RouteKey == "  route-key  ");
        }
    }

    [Fact]
    public async Task Handle_MissingRouteKey_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var cluster = await SeedClusterAsync(context);

            var request = new CreateProxyRouteRequest
            {
                RouteKey = "   ",
                ClusterId = cluster.Id,
                MatchPath = "/api/test"
            };

            var handler = new CreateProxyRouteCommandHandler(context, new ProxyRouteMapper());

            var response = await handler.Handle(new CreateProxyRouteCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Route key is required.");
        }
    }

    [Fact]
    public async Task Handle_DuplicateRouteKey_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var cluster = await SeedClusterAsync(context);

            context.Routes.Add(new Route
            {
                Id = Guid.NewGuid(),
                RouteKey = "route-key",
                ClusterId = cluster.Id,
                MatchPath = "/api/test"
            });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request = new CreateProxyRouteRequest
            {
                RouteKey = " route-key ",
                ClusterId = cluster.Id,
                MatchPath = "/api/test"
            };

            var handler = new CreateProxyRouteCommandHandler(context, new ProxyRouteMapper());

            var response = await handler.Handle(new CreateProxyRouteCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Route with key 'route-key' already exists.");
        }
    }

    [Fact]
    public async Task Handle_MissingCluster_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var request = new CreateProxyRouteRequest
            {
                RouteKey = "route-key",
                ClusterId = Guid.NewGuid(),
                MatchPath = "/api/test"
            };

            var handler = new CreateProxyRouteCommandHandler(context, new ProxyRouteMapper());

            var response = await handler.Handle(new CreateProxyRouteCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be($"Cluster '{request.ClusterId}' was not found.");
        }
    }

    private static async Task<Cluster> SeedClusterAsync(
        ApplicationDbContext context)
    {
        var cluster = new Cluster
        {
            Id = Guid.NewGuid(),
            Name = "Cluster A",
            DestinationAddress = "https://service.local"
        };

        context.Clusters.Add(cluster);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        return cluster;
    }
}
