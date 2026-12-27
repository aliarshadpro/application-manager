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
using ApplicationEntity = AliArshadPro.ApplicationManager.Domain.Entities.Application;

namespace AliArshadPro.ApplicationManager.Api.IntegrationTests.Admin;

public class ProxyRoutesControllerTests : IClassFixture<ApiWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private static readonly string TestUserId = Guid.NewGuid().ToString();
    private readonly ApiWebApplicationFactory _factory;

    public ProxyRoutesControllerTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetRoutes_ReturnsSeededRoute()
    {
        var routeId = Guid.NewGuid();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var (application, service, cluster) = SeedProxyPrerequisites(db);
            var route = new Route
            {
                Id = routeId,
                RouteKey = $"route-{routeId:N}",
                MatchPath = "/api/test",
                ClusterId = cluster.Id,
                IsPublished = true,
                IsActive = true
            };
            db.Routes.Add(route);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var client = CreateAuthorizedClient();
        var response = await client.GetAsync("/api/v1/proxy/routes", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var result = JsonSerializer.Deserialize<Response<List<ProxyRouteDto>>>(payload, JsonOptions);

        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Result.Should().Contain(r => r.Id == routeId);
    }

    [Fact]
    public async Task GetRoute_WhenMissing_ReturnsNotFound()
    {
        var client = CreateAuthorizedClient();
        var response = await client.GetAsync($"/api/v1/proxy/routes/{Guid.NewGuid()}", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateRoute_CreatesAndNotifies()
    {
        var notifier = _factory.Services.GetRequiredService<TestProxyRefreshNotifier>();
        notifier.Reset();

        Guid clusterId;
        Guid serviceId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var (_, service, cluster) = SeedProxyPrerequisites(db);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            clusterId = cluster.Id;
            serviceId = service.Id;
        }

        var request = new CreateProxyRouteRequest
        {
            RouteKey = $"route-{Guid.NewGuid():N}",
            ClusterId = clusterId,
            MatchPath = "/api/v1/test",
            Methods = new[] { "GET", "POST" },
            PathPrefixToRemove = "/api",
            Order = 1,
            IsPublished = true
        };

        var client = CreateAuthorizedClient();
        var response = await client.PostAsync(
            "/api/v1/proxy/routes",
            new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var payload = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var result = JsonSerializer.Deserialize<Response<ProxyRouteDto>>(payload, JsonOptions);

        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Result.Should().NotBeNull();

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var saved = await db.Routes.FindAsync([result.Result!.Id], TestContext.Current.CancellationToken);
            saved.Should().NotBeNull();
            saved!.RouteKey.Should().Be(request.RouteKey);
        }

        notifier.CallCount.Should().Be(1);
    }

    [Fact]
    public async Task UpdateRoute_UpdatesAndNotifies()
    {
        var notifier = _factory.Services.GetRequiredService<TestProxyRefreshNotifier>();
        notifier.Reset();

        Guid clusterId;
        Guid serviceId;
        Guid routeId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var (_, service, cluster) = SeedProxyPrerequisites(db);
            var route = new Route
            {
                Id = Guid.NewGuid(),
                RouteKey = "route-old",
                ClusterId = cluster.Id,
                MatchPath = "/api/old",
                IsPublished = true,
                IsActive = true
            };
            db.Routes.Add(route);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            clusterId = cluster.Id;
            serviceId = service.Id;
            routeId = route.Id;
        }

        var request = new UpdateProxyRouteRequest
        {
            RouteKey = "route-updated",
            ServiceId = serviceId,
            ClusterId = clusterId,
            MatchPath = "/api/new",
            Methods = new[] { "GET" },
            PathPrefixToRemove = "/api",
            Order = 2,
            IsPublished = false
        };

        var client = CreateAuthorizedClient();
        var response = await client.PutAsync(
            $"/api/v1/proxy/routes/{routeId}",
            new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var updated = await db.Routes.FindAsync([routeId], TestContext.Current.CancellationToken);
            updated.Should().NotBeNull();
            updated!.RouteKey.Should().Be("route-old");
            updated.MatchPath.Should().Be("/api/old");
            updated.IsPublished.Should().BeTrue();
        }

        notifier.CallCount.Should().Be(1);
    }

    [Fact]
    public async Task DeleteRoute_RemovesAndNotifies()
    {
        var notifier = _factory.Services.GetRequiredService<TestProxyRefreshNotifier>();
        notifier.Reset();

        Guid routeId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var (_, service, cluster) = SeedProxyPrerequisites(db);
            var route = new Route
            {
                Id = Guid.NewGuid(),
                RouteKey = $"route-{Guid.NewGuid():N}",
                ClusterId = cluster.Id,
                MatchPath = "/api/test",
                IsPublished = true,
                IsActive = true
            };
            db.Routes.Add(route);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            routeId = route.Id;
        }

        var client = CreateAuthorizedClient();
        var response = await client.DeleteAsync($"/api/v1/proxy/routes/{routeId}", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var deleted = await db.Routes.FindAsync([routeId], TestContext.Current.CancellationToken);
            deleted.Should().BeNull();
        }

        notifier.CallCount.Should().Be(1);
    }

    private static (ApplicationEntity Application, Service Service, Cluster Cluster) SeedProxyPrerequisites(ApplicationDbContext db)
    {
        var application = new ApplicationEntity
        {
            Id = Guid.NewGuid(),
            Title = $"app-{Guid.NewGuid():N}"
        };
        var service = new Service
        {
            Id = Guid.NewGuid(),
            Title = $"service-{Guid.NewGuid():N}",
            ApplicationId = application.Id
        };
        var cluster = new Cluster
        {
            Id = Guid.NewGuid(),
            Name = $"cluster-{Guid.NewGuid():N}",
            DestinationAddress = "https://example.com"
        };

        db.Applications.Add(application);
        db.Services.Add(service);
        db.Clusters.Add(cluster);

        return (application, service, cluster);
    }

    private HttpClient CreateAuthorizedClient()
    {
        var client = _factory.CreateDefaultClient(new GatewaySignatureHandler());
        client.DefaultRequestHeaders.Add("X-User-Id", TestUserId);
        client.DefaultRequestHeaders.Add("X-User-Name", "Test User");
        client.DefaultRequestHeaders.Add("X-User-Roles", JsonSerializer.Serialize(new[] { "Admin" }));
        client.DefaultRequestHeaders.Add("X-User-Permissions-List", JsonSerializer.Serialize(new[] { "Permissions.ProxyRoute.List" }));
        client.DefaultRequestHeaders.Add("X-Test-User-Id", TestUserId);
        return client;
    }
}
