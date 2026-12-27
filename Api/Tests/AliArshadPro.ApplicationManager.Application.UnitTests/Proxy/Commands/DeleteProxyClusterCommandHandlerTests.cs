using AliArshadPro.ApplicationManager.Application.Proxy.Commands;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Proxy.Commands;

public class DeleteProxyClusterCommandHandlerTests
{
    [Fact]
    public async Task Handle_ClusterNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new DeleteProxyClusterCommandHandler(context);

            var response = await handler.Handle(new DeleteProxyClusterCommand(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Not found");
        }
    }

    [Fact]
    public async Task Handle_ExistingCluster_SoftDeletesCluster()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var cluster = new Cluster
            {
                Id = Guid.NewGuid(),
                Name = "Cluster A",
                DestinationAddress = "https://service.local"
            };
            context.Clusters.Add(cluster);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new DeleteProxyClusterCommandHandler(context);

            var response = await handler.Handle(new DeleteProxyClusterCommand(cluster.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            context.ChangeTracker.Clear();

            var deleted = await context.Clusters.FindAsync([cluster.Id], TestContext.Current.CancellationToken);
            deleted.Should().BeNull();

            var softDeleted = await context.Clusters.IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.Id == cluster.Id, TestContext.Current.CancellationToken);
            softDeleted.Should().NotBeNull();
            softDeleted!.IsDeleted.Should().BeTrue();
        }
    }
}
