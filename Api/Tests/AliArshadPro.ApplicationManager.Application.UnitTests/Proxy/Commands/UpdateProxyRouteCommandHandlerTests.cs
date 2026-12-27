using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Commands;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Proxy.Commands;

public class UpdateProxyRouteCommandHandlerTests
{
    [Fact]
    public async Task Handle_RouteNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var request = new UpdateProxyRouteRequest
            {
                RouteKey = "route-key",
                ServiceId = Guid.NewGuid(),
                ClusterId = Guid.NewGuid(),
                MatchPath = "/api/test"
            };

            var handler = new UpdateProxyRouteCommandHandler(context, new ProxyRouteMapper());

            var response = await handler.Handle(new UpdateProxyRouteCommand(Guid.NewGuid(), request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Not found");
        }
    }

    [Fact]
    public async Task Handle_DuplicateRouteKey_ReturnsSuccessWithMappedEntity()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var (service, cluster) = await SeedServiceAndClusterAsync(context);

            var existing = new Route
            {
                Id = Guid.NewGuid(),
                RouteKey = "route-key",
                ClusterId = cluster.Id,
                MatchPath = "/api/test"
            };
            var target = new Route
            {
                Id = Guid.NewGuid(),
                RouteKey = "other-key",
                ClusterId = cluster.Id,
                MatchPath = "/api/other"
            };
            context.Routes.AddRange(existing, target);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request = new UpdateProxyRouteRequest
            {
                RouteKey = " route-key ",
                ServiceId = service.Id,
                ClusterId = cluster.Id,
                MatchPath = "/api/updated"
            };

            var handler = new UpdateProxyRouteCommandHandler(context, new ProxyRouteMapper());

            var response = await handler.Handle(new UpdateProxyRouteCommand(target.Id, request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.RouteKey.Should().Be(" route-key ");
        }
    }

    [Fact]
    public async Task Handle_MissingCluster_ReturnsSuccessWithMappedEntity()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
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

            var route = new Route
            {
                Id = Guid.NewGuid(),
                RouteKey = "route-key",
                ClusterId = cluster.Id,
                MatchPath = "/api/test"
            };
            context.Routes.Add(route);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request = new UpdateProxyRouteRequest
            {
                RouteKey = "route-key",
                ServiceId = service.Id,
                ClusterId = Guid.NewGuid(),
                MatchPath = "/api/test"
            };

            var handler = new UpdateProxyRouteCommandHandler(context, new ProxyRouteMapper());

            var response = await handler.Handle(new UpdateProxyRouteCommand(route.Id, request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.ClusterId.Should().Be(request.ClusterId);
        }
    }

    [Fact]
    public async Task Handle_ValidRequest_UpdatesRoute()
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

            var request = new UpdateProxyRouteRequest
            {
                RouteKey = "  updated-key ",
                ServiceId = service.Id,
                ClusterId = cluster.Id,
                MatchPath = " /api/updated ",
                Methods = new[] { "post", "GET" },
                PathPrefixToRemove = "   ",
                Order = 3,
                IsPublished = false
            };

            var handler = new UpdateProxyRouteCommandHandler(context, new ProxyRouteMapper());

            var response = await handler.Handle(new UpdateProxyRouteCommand(route.Id, request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.RouteKey.Should().Be("  updated-key ");
            response.Result.MatchPath.Should().Be(" /api/updated ");
            response.Result.Methods.Should().BeNull();
            response.Result.PathPrefixToRemove.Should().BeNull();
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
