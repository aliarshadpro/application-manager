using AliArshadPro.ApplicationManager.Testing;
using System.Net;
using System.Text;
using System.Text.Json;
using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ApplicationEntity = AliArshadPro.ApplicationManager.Domain.Entities.Application;

namespace AliArshadPro.ApplicationManager.Api.IntegrationTests.Applications;

public class ApplicationsControllerTests : IClassFixture<ApiWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private static readonly string TestUserId = Guid.NewGuid().ToString();
    private readonly ApiWebApplicationFactory _factory;

    public ApplicationsControllerTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetApplications_ReturnsSeededApplication()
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
        var response = await client.GetAsync("/api/v1/applications?pageNumber=1&pageSize=25", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var result = JsonSerializer.Deserialize<Response<PagedResponse<ApplicationDto>>>(payload, JsonOptions);

        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Result.Data.Should().Contain(a => a.Id == applicationId);
    }

    [Fact]
    public async Task GetApplication_WhenMissing_ReturnsNotFound()
    {
        var client = CreateAuthorizedClient();
        var response = await client.GetAsync($"/api/v1/applications/{Guid.NewGuid()}", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateApplication_CreatesAndPersists()
    {
        var request = new CreateApplicationRequest { Title = $"app-{Guid.NewGuid():N}" };

        var client = CreateAuthorizedClient();
        var response = await client.PostAsync(
            "/api/v1/applications",
            new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var saved = await db.Applications.SingleOrDefaultAsync(a => a.Title == request.Title, TestContext.Current.CancellationToken);
            saved.Should().NotBeNull();
        }
    }

    [Fact]
    public async Task UpdateApplication_UpdatesTitle()
    {
        var applicationId = Guid.NewGuid();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Applications.Add(new ApplicationEntity { Id = applicationId, Title = $"app-{applicationId:N}" });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var request = new UpdateApplicationRequest
        {
            Id = applicationId,
            Title = $"app-updated-{applicationId:N}"
        };

        var client = CreateAuthorizedClient();
        var response = await client.PutAsync(
            $"/api/v1/applications/{applicationId}",
            new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var updated = await db.Applications.SingleAsync(a => a.Id == applicationId, TestContext.Current.CancellationToken);
            updated.Title.Should().Be(request.Title);
        }
    }

    [Fact]
    public async Task DeleteApplication_SoftDeletes()
    {
        var applicationId = Guid.NewGuid();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Applications.Add(new ApplicationEntity { Id = applicationId, Title = $"app-{applicationId:N}" });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var client = CreateAuthorizedClient();
        var response = await client.DeleteAsync($"/api/v1/applications/{applicationId}", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var deleted = await db.Applications.IgnoreQueryFilters().SingleOrDefaultAsync(a => a.Id == applicationId, TestContext.Current.CancellationToken);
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
