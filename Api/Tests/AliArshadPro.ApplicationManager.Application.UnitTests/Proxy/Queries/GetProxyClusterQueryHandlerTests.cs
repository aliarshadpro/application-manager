using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Queries;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Proxy.Queries;

public class GetProxyClusterQueryHandlerTests
{
    [Fact]
    public async Task Handle_ClusterNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new GetProxyClusterQueryHandler(context, new ClusterMapper());

            var response = await handler.Handle(new GetProxyClusterQuery(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Cluster not found.");
        }
    }

    [Fact]
    public async Task Handle_ClusterFound_ReturnsCluster()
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

            var handler = new GetProxyClusterQueryHandler(context, new ClusterMapper());

            var response = await handler.Handle(new GetProxyClusterQuery(cluster.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Id.Should().Be(cluster.Id);
            response.Result.Name.Should().Be("Cluster A");
        }
    }
}
