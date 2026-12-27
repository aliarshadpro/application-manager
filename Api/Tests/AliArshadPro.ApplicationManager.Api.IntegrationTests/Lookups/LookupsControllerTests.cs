using AliArshadPro.ApplicationManager.Testing;
using System.Net;
using System.Text.Json;
using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using ApplicationEntity = AliArshadPro.ApplicationManager.Domain.Entities.Application;

namespace AliArshadPro.ApplicationManager.Api.IntegrationTests.Lookups;

public class LookupsControllerTests : IClassFixture<ApiWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private static readonly string TestUserId = Guid.NewGuid().ToString();
    private readonly ApiWebApplicationFactory _factory;

    public LookupsControllerTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetApplicationsLookup_ReturnsSeededApplication()
    {
        var applicationId = Guid.NewGuid();
        var title = $"app-{applicationId:N}";

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Applications.Add(new ApplicationEntity { Id = applicationId, Title = title });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var client = CreateAuthorizedClient();
        var response = await client.GetAsync("/api/v1/lookups/applications", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var result = JsonSerializer.Deserialize<Response<List<LookupDto>>>(payload, JsonOptions);

        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Result.Should().Contain(a => a.Id == applicationId && a.Name == title);
    }

    [Fact]
    public async Task GetServicesLookup_FiltersByApplication()
    {
        Guid applicationId;
        Guid serviceId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var application = new ApplicationEntity { Id = Guid.NewGuid(), Title = $"app-{Guid.NewGuid():N}" };
            var service = new Service
            {
                Id = Guid.NewGuid(),
                Title = $"service-{Guid.NewGuid():N}",
                ApplicationId = application.Id
            };

            db.Applications.Add(application);
            db.Services.Add(service);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            applicationId = application.Id;
            serviceId = service.Id;
        }

        var client = CreateAuthorizedClient();
        var response = await client.GetAsync($"/api/v1/lookups/services?applicationId={applicationId}", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var result = JsonSerializer.Deserialize<Response<List<LookupDto>>>(payload, JsonOptions);

        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Result.Should().Contain(s => s.Id == serviceId);
    }

    private HttpClient CreateAuthorizedClient()
    {
        var client = _factory.CreateDefaultClient(new GatewaySignatureHandler());
        client.DefaultRequestHeaders.Add("X-User-Id", TestUserId);
        client.DefaultRequestHeaders.Add("X-User-Name", "Test User");
        client.DefaultRequestHeaders.Add("X-User-Roles", JsonSerializer.Serialize(new[] { "Admin" }));
        client.DefaultRequestHeaders.Add("X-Test-User-Id", TestUserId);
        return client;
    }
}
