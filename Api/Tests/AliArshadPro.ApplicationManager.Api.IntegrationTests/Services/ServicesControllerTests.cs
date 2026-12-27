using AliArshadPro.ApplicationManager.Testing;
using System.Net;
using System.Text;
using System.Text.Json;
using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ApplicationEntity = AliArshadPro.ApplicationManager.Domain.Entities.Application;

namespace AliArshadPro.ApplicationManager.Api.IntegrationTests.Services;

public class ServicesControllerTests : IClassFixture<ApiWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private static readonly string TestUserId = Guid.NewGuid().ToString();
    private readonly ApiWebApplicationFactory _factory;

    public ServicesControllerTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetServices_ReturnsSeededService()
    {
        var serviceId = Guid.NewGuid();

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var application = new ApplicationEntity { Id = Guid.NewGuid(), Title = $"app-{Guid.NewGuid():N}" };
            var service = new Service
            {
                Id = serviceId,
                Title = $"service-{serviceId:N}",
                ApplicationId = application.Id
            };

            db.Applications.Add(application);
            db.Services.Add(service);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var client = CreateAuthorizedClient();
        var response = await client.GetAsync("/api/v1/services?pageNumber=1&pageSize=25", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var result = JsonSerializer.Deserialize<Response<PagedResponse<ServiceDto>>>(payload, JsonOptions);

        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Result.Data.Should().Contain(s => s.Id == serviceId);
    }

    [Fact]
    public async Task GetService_WhenMissing_ReturnsNotFound()
    {
        var client = CreateAuthorizedClient();
        var response = await client.GetAsync($"/api/v1/services/{Guid.NewGuid()}", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateService_CreatesAndPersists()
    {
        Guid applicationId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var application = new ApplicationEntity { Id = Guid.NewGuid(), Title = $"app-{Guid.NewGuid():N}" };
            db.Applications.Add(application);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            applicationId = application.Id;
        }

        var request = new CreateServiceRequest
        {
            ApplicationId = applicationId,
            Title = $"service-{Guid.NewGuid():N}",
            Permissions = []
        };

        var client = CreateAuthorizedClient();
        var response = await client.PostAsync(
            "/api/v1/services",
            new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var saved = await db.Services.SingleOrDefaultAsync(s => s.Title == request.Title, TestContext.Current.CancellationToken);
            saved.Should().NotBeNull();
        }
    }

    [Fact]
    public async Task UpdateService_UpdatesTitle()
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

        var request = new UpdateServiceRequest
        {
            Id = serviceId,
            ApplicationId = applicationId,
            Title = $"service-updated-{serviceId:N}",
            Permissions = []
        };

        var client = CreateAuthorizedClient();
        var response = await client.PutAsync(
            $"/api/v1/services/{serviceId}",
            new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var updated = await db.Services.SingleAsync(s => s.Id == serviceId, TestContext.Current.CancellationToken);
            updated.Title.Should().Be(request.Title);
        }
    }

    [Fact]
    public async Task DeleteService_SoftDeletes()
    {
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
            serviceId = service.Id;
        }

        var client = CreateAuthorizedClient();
        var response = await client.DeleteAsync($"/api/v1/services/{serviceId}", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var deleted = await db.Services.IgnoreQueryFilters().SingleOrDefaultAsync(s => s.Id == serviceId, TestContext.Current.CancellationToken);
            deleted.Should().NotBeNull();
            deleted!.IsDeleted.Should().BeTrue();
        }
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
