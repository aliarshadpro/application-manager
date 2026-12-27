using System.Net;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using AliArshadPro.ApplicationManager.Testing;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Yarp.ReverseProxy.Configuration;
using ApplicationEntity = AliArshadPro.ApplicationManager.Domain.Entities.Application;

namespace AliArshadPro.ApplicationManager.ApiGateway.IntegrationTests;

public class ProxyConfigSyncTests : IClassFixture<ApiGatewayWebApplicationFactory>
{
    private readonly ApiGatewayWebApplicationFactory _factory;

    public ProxyConfigSyncTests(ApiGatewayWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Refresh_SeedsDynamicProxyConfigFromDatabase()
    {
        var clusterId = Guid.NewGuid();
        var routeKey = "route-echo";

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var application = new ApplicationEntity { Id = Guid.NewGuid(), Title = "Test App" };
            var service = new Service
            {
                Id = Guid.NewGuid(),
                Title = "Test Service",
                ApplicationId = application.Id
            };
            var cluster = new Cluster
            {
                Id = clusterId,
                Name = "cluster-echo",
                DestinationAddress = "http://localhost:6550/"
            };
            var route = new Route
            {
                Id = Guid.NewGuid(),
                RouteKey = routeKey,
                MatchPath = "/api/v1/echo/{**catch-all}",
                PathPrefixToRemove = "/api/v1/echo",
                AllowedMethods = "GET",
                ClusterId = cluster.Id,
                IsPublished = true,
                IsActive = true,
                IsDeleted = false
            };

            db.Applications.Add(application);
            db.Services.Add(service);
            db.Clusters.Add(cluster);
            db.Routes.Add(route);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        using var client = _factory.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/proxy/refresh");
        request.Headers.Add("X-Test-Auth", "fail");
        ProxyRefreshEndpointTests.Sign(request, TestConfiguration.SignatureSecret, DateTimeOffset.UtcNow);

        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var provider = _factory.Services.GetRequiredService<IProxyConfigProvider>();
        var config = provider.GetConfig();

        config.Routes.Should().ContainSingle(route => route.RouteId == routeKey);
        config.Clusters.Should().ContainSingle(cluster => cluster.ClusterId == "cluster-echo");
    }
}
