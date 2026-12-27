using AliArshadPro.ApplicationManager.Application.Proxy.Commands;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Proxy.Commands;

public class DeleteProxyRouteCommandHandlerTests
{
    [Fact]
    public async Task Handle_RouteNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new DeleteProxyRouteCommandHandler(context);

            var response = await handler.Handle(new DeleteProxyRouteCommand(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Not found");
        }
    }

    [Fact]
    public async Task Handle_ExistingRoute_SoftDeletesRoute()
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
                MatchPath = "/api/test"
            };
            context.Routes.Add(route);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new DeleteProxyRouteCommandHandler(context);

            var response = await handler.Handle(new DeleteProxyRouteCommand(route.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            context.ChangeTracker.Clear();

            var deleted = await context.Routes.FindAsync([route.Id], TestContext.Current.CancellationToken);
            deleted.Should().BeNull();

            var softDeleted = await context.Routes.IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => r.Id == route.Id, TestContext.Current.CancellationToken);
            softDeleted.Should().NotBeNull();
            softDeleted!.IsDeleted.Should().BeTrue();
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
