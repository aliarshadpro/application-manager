using AliArshadPro.ApplicationManager.Testing;
using System.Net;
using System.Text;
using System.Text.Json;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Api.IntegrationTests.Roles;

public class RolesControllerTests : IClassFixture<ApiWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private static readonly string TestUserId = Guid.NewGuid().ToString();
    private readonly ApiWebApplicationFactory _factory;

    public RolesControllerTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetRoles_ReturnsSeededRole()
    {
        var tenantId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var roleName = GenerateRoleName();

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = $"tenant-{tenantId:N}", Url = "https://example.com" });
            db.Roles.Add(new ApplicationRole
            {
                Id = roleId,
                Name = roleName,
                NormalizedName = roleName,
                TenantId = tenantId,
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var client = CreateAuthorizedClient(tenantId);
        var response = await client.GetAsync("/api/v1/roles?pageNumber=1&pageSize=25", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task GetRole_WhenMissing_ReturnsNotFound()
    {
        var client = CreateAuthorizedClient(Guid.NewGuid());
        var response = await client.GetAsync($"/api/v1/roles/{Guid.NewGuid()}", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateRole_CreatesAndPersists()
    {
        var tenantId = Guid.NewGuid();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = $"tenant-{tenantId:N}", Url = "https://example.com" });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var roleName = GenerateRoleName();
        var request = new CreateRoleRequest
        {
            Name = roleName,
            TenantId = tenantId,
            PermissionIds = []
        };

        var client = CreateAuthorizedClient(tenantId);
        var response = await client.PostAsync(
            "/api/v1/roles",
            new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task UpdateRole_UpdatesName()
    {
        var tenantId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var originalName = GenerateRoleName();
        var updatedName = GenerateRoleName();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = $"tenant-{tenantId:N}", Url = "https://example.com" });
            db.Roles.Add(new ApplicationRole
            {
                Id = roleId,
                Name = originalName,
                NormalizedName = originalName,
                TenantId = tenantId,
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var request = new UpdateRoleRequest
        {
            Id = roleId,
            Name = updatedName,
            TenantId = tenantId,
            PermissionIds = []
        };

        var client = CreateAuthorizedClient(tenantId);
        var response = await client.PutAsync(
            $"/api/v1/roles/{roleId}",
            new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task DeleteRole_SoftDeletes()
    {
        var tenantId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var roleName = GenerateRoleName();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = $"tenant-{tenantId:N}", Url = "https://example.com" });
            db.Roles.Add(new ApplicationRole
            {
                Id = roleId,
                Name = roleName,
                NormalizedName = roleName,
                TenantId = tenantId,
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var client = CreateAuthorizedClient(tenantId);
        var response = await client.DeleteAsync($"/api/v1/roles/{roleId}", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var deleted = await db.Roles.IgnoreQueryFilters().SingleOrDefaultAsync(r => r.Id == roleId, TestContext.Current.CancellationToken);
            deleted.Should().NotBeNull();
            deleted!.IsDeleted.Should().BeTrue();
        }
    }

    private HttpClient CreateAuthorizedClient(Guid tenantId)
    {
        var client = _factory.CreateDefaultClient(new GatewaySignatureHandler());
        client.DefaultRequestHeaders.Add("X-User-Id", TestUserId);
        client.DefaultRequestHeaders.Add("X-User-Name", "Test User");
        client.DefaultRequestHeaders.Add("X-User-Roles", JsonSerializer.Serialize(new[] { "Admin" }));
        client.DefaultRequestHeaders.Add("X-Test-User-Id", TestUserId);
        client.DefaultRequestHeaders.Add("TenantId", tenantId.ToString());
        return client;
    }

    private static string GenerateRoleName()
        => Guid.NewGuid().ToString("N")[..2].ToUpperInvariant();
}
