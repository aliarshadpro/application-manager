using AliArshadPro.ApplicationManager.Testing;
using System.Net;
using System.Text;
using System.Text.Json;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Api.IntegrationTests.Admin;

public class ProxyClustersControllerTests : IClassFixture<ApiWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private static readonly string TestUserId = Guid.NewGuid().ToString();
    private readonly ApiWebApplicationFactory _factory;

    public ProxyClustersControllerTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetClusters_ReturnsSeededCluster()
    {
        var clusterId = Guid.NewGuid();

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Clusters.Add(new Cluster
            {
                Id = clusterId,
                Name = $"cluster-{clusterId:N}",
                DestinationAddress = "https://example.com"
            });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var client = CreateAuthorizedClient();
        var response = await client.GetAsync("/api/v1/proxy/clusters", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var result = JsonSerializer.Deserialize<Response<List<ClusterDto>>>(payload, JsonOptions);

        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Result.Should().Contain(c => c.Id == clusterId);
    }

    [Fact]
    public async Task GetCluster_WhenMissing_ReturnsNotFound()
    {
        var client = CreateAuthorizedClient();
        var response = await client.GetAsync($"/api/v1/proxy/clusters/{Guid.NewGuid()}", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateCluster_CreatesAndNotifies()
    {
        var notifier = _factory.Services.GetRequiredService<TestProxyRefreshNotifier>();
        notifier.Reset();

        var request = new CreateClusterRequest
        {
            Name = $"cluster-{Guid.NewGuid():N}",
            DestinationAddress = "https://cluster.example.com",
            SwaggerPrefixPath = "/swagger",
            SwaggerMetadataPath = "/swagger/v1/swagger.json",
            ExposeSwagger = true
        };

        var client = CreateAuthorizedClient();
        var response = await client.PostAsync(
            "/api/v1/proxy/clusters",
            new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var payload = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var result = JsonSerializer.Deserialize<Response<ClusterDto>>(payload, JsonOptions);

        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Result.Should().NotBeNull();

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var saved = await db.Clusters.FindAsync([result.Result!.Id], TestContext.Current.CancellationToken);
            saved.Should().NotBeNull();
            saved!.Name.Should().Be(request.Name);
        }

        notifier.CallCount.Should().Be(1);
    }

    [Fact]
    public async Task UpdateCluster_UpdatesAndNotifies()
    {
        var notifier = _factory.Services.GetRequiredService<TestProxyRefreshNotifier>();
        notifier.Reset();

        var clusterId = Guid.NewGuid();
        var originalName = $"cluster-{clusterId:N}";
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Clusters.Add(new Cluster
            {
                Id = clusterId,
                Name = originalName,
                DestinationAddress = "https://old.example.com"
            });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var request = new UpdateClusterRequest
        {
            Id = clusterId,
            Name = $"cluster-updated-{clusterId:N}",
            DestinationAddress = "https://new.example.com",
            SwaggerPrefixPath = "/swagger",
            SwaggerMetadataPath = "/swagger/v1/swagger.json",
            ExposeSwagger = false
        };

        var client = CreateAuthorizedClient();
        var response = await client.PutAsync(
            $"/api/v1/proxy/clusters/{clusterId}",
            new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var updated = await db.Clusters.FindAsync([clusterId], TestContext.Current.CancellationToken);
            updated.Should().NotBeNull();
            updated!.Name.Should().Be(originalName);
            updated.DestinationAddress.Should().Be("https://old.example.com");
            updated.ExposeSwagger.Should().BeTrue();
        }

        notifier.CallCount.Should().Be(1);
    }

    [Fact]
    public async Task DeleteCluster_RemovesAndNotifies()
    {
        var notifier = _factory.Services.GetRequiredService<TestProxyRefreshNotifier>();
        notifier.Reset();

        var clusterId = Guid.NewGuid();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Clusters.Add(new Cluster
            {
                Id = clusterId,
                Name = $"cluster-{clusterId:N}",
                DestinationAddress = "https://example.com"
            });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var client = CreateAuthorizedClient();
        var response = await client.DeleteAsync($"/api/v1/proxy/clusters/{clusterId}", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var deleted = await db.Clusters.FindAsync([clusterId], TestContext.Current.CancellationToken);
            deleted.Should().BeNull();
        }

        notifier.CallCount.Should().Be(1);
    }

    private HttpClient CreateAuthorizedClient()
    {
        var client = _factory.CreateDefaultClient(new GatewaySignatureHandler());
        client.DefaultRequestHeaders.Add("X-User-Id", TestUserId);
        client.DefaultRequestHeaders.Add("X-User-Name", "Test User");
        client.DefaultRequestHeaders.Add("X-User-Roles", JsonSerializer.Serialize(new[] { "Admin" }));
        client.DefaultRequestHeaders.Add("X-User-Permissions-List", JsonSerializer.Serialize(new[] { "Permissions.ProxyCluster.List" }));
        client.DefaultRequestHeaders.Add("X-Test-User-Id", TestUserId);
        return client;
    }
}
