using AliArshadPro.ApplicationManager.Testing;
using System.Net;
using System.Text;
using System.Text.Json;
using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using ApplicationEntity = AliArshadPro.ApplicationManager.Domain.Entities.Application;

namespace AliArshadPro.ApplicationManager.Api.IntegrationTests.Permissions;

public class PermissionsControllerTests : IClassFixture<ApiWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly ApiWebApplicationFactory _factory;

    public PermissionsControllerTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetPermissions_ReturnsSeededPermission()
    {
        var permissionId = Guid.NewGuid();

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var application = new ApplicationEntity { Id = Guid.NewGuid(), Title = $"Test App {Guid.NewGuid():N}" };
            var service = new Service
            {
                Id = Guid.NewGuid(),
                Title = "Test Service",
                ApplicationId = application.Id
            };
            var permission = new Permission
            {
                Id = permissionId,
                Name = "Read",
                Value = "permissions.read",
                ApiEndpoint = "/permissions",
                HttpVerb = HttpVerbs.Get,
                ServiceId = service.Id
            };

            db.Applications.Add(application);
            db.Services.Add(service);
            db.Permissions.Add(permission);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var client = _factory.CreateDefaultClient(new GatewaySignatureHandler());
        var response = await client.GetAsync("/api/v1/permissions?pageNumber=1&pageSize=25", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var result = JsonSerializer.Deserialize<Response<PagedResponse<PermissionDto>>>(payload, JsonOptions);

        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Result.Data.Should().Contain(p => p.Id == permissionId);
    }

    [Fact]
    public async Task GetPermission_WhenMissing_ReturnsNotFound()
    {
        var client = _factory.CreateDefaultClient(new GatewaySignatureHandler());
        var response = await client.GetAsync($"/api/v1/permissions/{Guid.NewGuid()}", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdatePermission_WithIdMismatch_ReturnsBadRequest()
    {
        var serviceId = Guid.NewGuid();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var application = new ApplicationEntity { Id = Guid.NewGuid(), Title = "Test App" };
            var service = new Service
            {
                Id = serviceId,
                Title = "Test Service",
                ApplicationId = application.Id
            };

            db.Applications.Add(application);
            db.Services.Add(service);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var routeId = Guid.NewGuid();
        var request = new UpdatePermissionRequest
        {
            Id = Guid.NewGuid(),
            Name = "Read",
            Value = "permissions.read",
            ApiEndpoint = "/permissions",
            HttpVerb = HttpVerbs.Get,
            ServiceId = serviceId
        };

        var client = _factory.CreateDefaultClient(new GatewaySignatureHandler());
        var response = await client.PutAsync(
            $"/api/v1/permissions/{routeId}",
            new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
