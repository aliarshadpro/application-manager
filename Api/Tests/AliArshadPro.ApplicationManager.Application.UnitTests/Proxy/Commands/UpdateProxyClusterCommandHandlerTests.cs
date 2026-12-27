using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Commands;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Proxy.Commands;

public class UpdateProxyClusterCommandHandlerTests
{
    [Fact]
    public async Task Handle_ClusterNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var request = new UpdateClusterRequest
            {
                Name = "Cluster A",
                DestinationAddress = "https://service.local"
            };

            var handler = new UpdateProxyClusterCommandHandler(context, new ClusterMapper());

            var response = await handler.Handle(new UpdateProxyClusterCommand(Guid.NewGuid(), request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Not found");
        }
    }

    [Fact]
    public async Task Handle_DuplicateName_ReturnsSuccessWithMappedEntity()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var existing = new Cluster
            {
                Id = Guid.NewGuid(),
                Name = "Cluster A",
                DestinationAddress = "https://a.local"
            };
            var target = new Cluster
            {
                Id = Guid.NewGuid(),
                Name = "Cluster B",
                DestinationAddress = "https://b.local"
            };
            context.Clusters.AddRange(existing, target);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request = new UpdateClusterRequest
            {
                Name = " Cluster A ",
                DestinationAddress = "https://updated.local",
                ExposeSwagger = false
            };

            var handler = new UpdateProxyClusterCommandHandler(context, new ClusterMapper());

            var response = await handler.Handle(new UpdateProxyClusterCommand(target.Id, request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Name.Should().Be(" Cluster A ");
        }
    }

    [Fact]
    public async Task Handle_ValidRequest_UpdatesCluster()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var cluster = new Cluster
            {
                Id = Guid.NewGuid(),
                Name = "Cluster A",
                DestinationAddress = "https://a.local",
                SwaggerPrefixPath = "/swagger",
                ExposeSwagger = true
            };
            context.Clusters.Add(cluster);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request = new UpdateClusterRequest
            {
                Name = "  Cluster Updated ",
                DestinationAddress = "https://updated.local",
                SwaggerPrefixPath = "/docs",
                SwaggerMetadataPath = "/docs/v1.json",
                ExposeSwagger = false
            };

            var handler = new UpdateProxyClusterCommandHandler(context, new ClusterMapper());

            var response = await handler.Handle(new UpdateProxyClusterCommand(cluster.Id, request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Name.Should().Be("  Cluster Updated ");

            var updated = await context.Clusters.FindAsync([cluster.Id], TestContext.Current.CancellationToken);
            updated.Should().NotBeNull();
            updated!.DestinationAddress.Should().Be("https://a.local");
            updated.ExposeSwagger.Should().BeTrue();
        }
    }
}
