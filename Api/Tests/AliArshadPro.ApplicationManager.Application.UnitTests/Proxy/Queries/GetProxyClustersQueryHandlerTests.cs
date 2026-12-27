using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Queries;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Proxy.Queries;

public class GetProxyClustersQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsClustersOrderedByName()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            context.Clusters.Add(new Cluster
            {
                Id = Guid.NewGuid(),
                Name = "B Cluster",
                DestinationAddress = "https://b.local"
            });
            context.Clusters.Add(new Cluster
            {
                Id = Guid.NewGuid(),
                Name = "A Cluster",
                DestinationAddress = "https://a.local"
            });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetProxyClustersQueryHandler(context, new ClusterMapper());

            var response = await handler.Handle(new GetProxyClustersQuery(), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Select(c => c.Name).Should().ContainInOrder("A Cluster", "B Cluster");
        }
    }
}
