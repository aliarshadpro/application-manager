using AliArshadPro.ApplicationManager.Testing;
using System.Net;
using System.Text;
using System.Text.Json;
using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Api.IntegrationTests.SubscriptionPlans;

public class SubscriptionPlansControllerTests : IClassFixture<ApiWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private static readonly string TestUserId = Guid.NewGuid().ToString();
    private readonly ApiWebApplicationFactory _factory;

    public SubscriptionPlansControllerTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetSubscriptionPlans_ReturnsSeededPlan()
    {
        var planId = Guid.NewGuid();
        var title = $"plan-{planId:N}";

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.SubscriptionPlans.Add(new SubscriptionPlan { Id = planId, Title = title });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var client = CreateAuthorizedClient();
        var response = await client.GetAsync("/api/v1/subscriptionplans?pageNumber=1&pageSize=25", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var result = JsonSerializer.Deserialize<Response<PagedResponse<SubscriptionPlanDto>>>(payload, JsonOptions);

        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Result.Data.Should().Contain(p => p.Id == planId);
    }

    [Fact]
    public async Task GetSubscriptionPlan_WhenMissing_ReturnsNotFound()
    {
        var client = CreateAuthorizedClient();
        var response = await client.GetAsync($"/api/v1/subscriptionplans/{Guid.NewGuid()}", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateSubscriptionPlan_CreatesAndPersists()
    {
        var request = new CreateSubscriptionPlanRequest
        {
            Title = $"plan-{Guid.NewGuid():N}",
            ServiceIds = []
        };

        var client = CreateAuthorizedClient();
        var response = await client.PostAsync(
            "/api/v1/subscriptionplans",
            new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var saved = await db.SubscriptionPlans.SingleOrDefaultAsync(p => p.Title == request.Title, TestContext.Current.CancellationToken);
            saved.Should().NotBeNull();
        }
    }

    [Fact]
    public async Task UpdateSubscriptionPlan_UpdatesTitle()
    {
        var planId = Guid.NewGuid();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.SubscriptionPlans.Add(new SubscriptionPlan { Id = planId, Title = $"plan-{planId:N}" });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var request = new UpdateSubscriptionPlanRequest
        {
            Id = planId,
            Title = $"plan-updated-{planId:N}",
            ServiceIds = []
        };

        var client = CreateAuthorizedClient();
        var response = await client.PutAsync(
            $"/api/v1/subscriptionplans/{planId}",
            new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var updated = await db.SubscriptionPlans.SingleAsync(p => p.Id == planId, TestContext.Current.CancellationToken);
            updated.Title.Should().Be(request.Title);
        }
    }

    [Fact]
    public async Task DeleteSubscriptionPlan_SoftDeletes()
    {
        var planId = Guid.NewGuid();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.SubscriptionPlans.Add(new SubscriptionPlan { Id = planId, Title = $"plan-{planId:N}" });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var client = CreateAuthorizedClient();
        var response = await client.DeleteAsync($"/api/v1/subscriptionplans/{planId}", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var deleted = await db.SubscriptionPlans.IgnoreQueryFilters().SingleOrDefaultAsync(p => p.Id == planId, TestContext.Current.CancellationToken);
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
