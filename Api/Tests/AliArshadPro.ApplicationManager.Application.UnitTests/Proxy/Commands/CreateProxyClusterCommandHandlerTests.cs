using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Proxy.Commands;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Proxy.Commands;

public class CreateProxyClusterCommandHandlerTests
{
    [Fact]
    public async Task Handle_ValidRequest_PersistsCluster()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var request = new CreateClusterRequest
            {
                Name = "  Cluster A  ",
                DestinationAddress = " https://service.local ",
                SwaggerPrefixPath = "/swagger",
                SwaggerMetadataPath = "/swagger/v1.json",
                ExposeSwagger = true
            };

            var handler = new CreateProxyClusterCommandHandler(context, new ClusterMapper());

            var response = await handler.Handle(new CreateProxyClusterCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Name.Should().Be("  Cluster A  ");
            context.Clusters.Should().ContainSingle(c => c.Name == "  Cluster A  ");
        }
    }

    [Fact]
    public async Task Handle_DuplicateName_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            context.Clusters.Add(new Cluster
            {
                Id = Guid.NewGuid(),
                Name = "Cluster A",
                DestinationAddress = "https://existing.local"
            });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request = new CreateClusterRequest
            {
                Name = " Cluster A ",
                DestinationAddress = "https://new.local"
            };

            var handler = new CreateProxyClusterCommandHandler(context, new ClusterMapper());

            var response = await handler.Handle(new CreateProxyClusterCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Cluster with name 'Cluster A' already exists.");
        }
    }

    [Fact]
    public async Task Handle_MissingName_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var request = new CreateClusterRequest
            {
                Name = "   ",
                DestinationAddress = "https://service.local"
            };

            var handler = new CreateProxyClusterCommandHandler(context, new ClusterMapper());

            var response = await handler.Handle(new CreateProxyClusterCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Name is required.");
        }
    }
}
