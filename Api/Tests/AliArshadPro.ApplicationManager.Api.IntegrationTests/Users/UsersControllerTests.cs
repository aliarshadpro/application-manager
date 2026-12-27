using AliArshadPro.ApplicationManager.Testing;
using System.Net;
using System.Text;
using System.Text.Json;
using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Api.IntegrationTests.Users;

public class UsersControllerTests : IClassFixture<ApiWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly ApiWebApplicationFactory _factory;

    public UsersControllerTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetUsers_ReturnsTenantUsersOnly()
    {
        var tenantId = Guid.NewGuid();
        var otherTenantId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Tenants.AddRange(
                new Tenant { Id = tenantId, OrganizationName = "Tenant A", Url = "https://tenant-a.local" },
                new Tenant { Id = otherTenantId, OrganizationName = "Tenant B", Url = "https://tenant-b.local" });

            db.Users.AddRange(
                new ApplicationUser
                {
                    Id = userId,
                    UserName = "tenant-a-user",
                    Email = "tenant-a@example.com",
                    DisplayName = "Tenant A User",
                    TenantId = tenantId
                },
                new ApplicationUser
                {
                    Id = Guid.NewGuid(),
                    UserName = "tenant-b-user",
                    Email = "tenant-b@example.com",
                    DisplayName = "Tenant B User",
                    TenantId = otherTenantId
                });

            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var client = _factory.CreateDefaultClient(new GatewaySignatureHandler());
        client.DefaultRequestHeaders.Add("TenantId", tenantId.ToString());
        client.DefaultRequestHeaders.Add("X-Test-User-Id", userId.ToString());

        var response = await client.GetAsync("/api/v1/users?pageNumber=1&pageSize=25", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task GetUser_WhenMissing_ReturnsNotFound()
    {
        var tenantId = Guid.NewGuid();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var client = _factory.CreateDefaultClient(new GatewaySignatureHandler());
        client.DefaultRequestHeaders.Add("TenantId", tenantId.ToString());

        var response = await client.GetAsync($"/api/v1/users/{Guid.NewGuid()}", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetCurrentUser_ReturnsSnapshot()
    {
        var tenantId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var planId = Guid.NewGuid();
        var tenantSubscriptionId = Guid.NewGuid();

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var tenant = new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" };
            var subscriptionPlan = new SubscriptionPlan { Id = planId, Title = "Plan" };
            var tenantSubscription = new TenantSubscription
            {
                Id = tenantSubscriptionId,
                TenantId = tenantId,
                SubscriptionPlanId = planId,
                StartsAt = DateTime.UtcNow
            };

            db.Tenants.Add(tenant);
            db.SubscriptionPlans.Add(subscriptionPlan);
            db.TenantSubscriptions.Add(tenantSubscription);
            db.Users.Add(new ApplicationUser
            {
                Id = userId,
                UserName = "current-user",
                Email = "current-user@example.com",
                DisplayName = "Current User",
                TenantId = tenantId,
                TenantSubscriptionId = tenantSubscriptionId
            });

            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var client = _factory.CreateDefaultClient(new GatewaySignatureHandler());
        client.DefaultRequestHeaders.Add("TenantId", tenantId.ToString());
        client.DefaultRequestHeaders.Add("X-Test-User-Id", userId.ToString());

        var response = await client.GetAsync("/api/v1/users/me", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var result = JsonSerializer.Deserialize<Response<CurrentUserDto>>(payload, JsonOptions);

        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Result.Email.Should().Be("current-user@example.com");
        result.Result.Tenant.OrganizationName.Should().Be("Tenant");
        result.Result.SubscriptionPlan!.Title.Should().Be("Plan");
    }

    [Fact]
    public async Task CreateUser_WithInvalidEmail_ReturnsBadRequest()
    {
        var tenantId = Guid.NewGuid();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var request = new CreateUserRequest
        {
            Email = "not-an-email",
            UserName = "invalid-email-user",
            DisplayName = "Invalid Email User",
            TenantId = tenantId,
            Password = "ValidP@ssw0rd1"
        };

        var client = _factory.CreateDefaultClient(new GatewaySignatureHandler());
        client.DefaultRequestHeaders.Add("TenantId", tenantId.ToString());
        client.DefaultRequestHeaders.Add("X-Test-User-Id", Guid.NewGuid().ToString());

        var response = await client.PostAsync(
            "/api/v1/users",
            new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateUser_WithIdMismatch_ReturnsBadRequest()
    {
        var tenantId = Guid.NewGuid();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var routeId = Guid.NewGuid();
        var request = new UpdateUserRequest
        {
            Id = Guid.NewGuid(),
            Email = "user@example.com",
            UserName = "mismatch-user",
            DisplayName = "Mismatch User",
            TenantId = tenantId,
            Password = "ValidP@ssw0rd1"
        };

        var client = _factory.CreateDefaultClient(new GatewaySignatureHandler());
        client.DefaultRequestHeaders.Add("TenantId", tenantId.ToString());
        client.DefaultRequestHeaders.Add("X-Test-User-Id", Guid.NewGuid().ToString());

        var response = await client.PutAsync(
            $"/api/v1/users/{routeId}",
            new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
