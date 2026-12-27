using System.Net;
using AliArshadPro.ApplicationManager.ApiGateway.Middlewares;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using ApplicationEntity = AliArshadPro.ApplicationManager.Domain.Entities.Application;

namespace AliArshadPro.ApplicationManager.ApiGateway.IntegrationTests;

public class PermissionVerificationMiddlewareTests : IClassFixture<ApiGatewayWebApplicationFactory>
{
    private const string WidgetPermission = "Permissions.Widget.View";
    private readonly ApiGatewayWebApplicationFactory _factory;

    public PermissionVerificationMiddlewareTests(ApiGatewayWebApplicationFactory factory)
    {
        _factory = factory;

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (db.Permissions.Any(p => p.Name == WidgetPermission)) return;

        var application = new ApplicationEntity { Id = Guid.NewGuid(), Title = "Widgets" };
        var service = new Service { Id = Guid.NewGuid(), Title = "Widget Service", ApplicationId = application.Id };
        db.Applications.Add(application);
        db.Services.Add(service);
        db.Permissions.Add(new Permission
        {
            Name = WidgetPermission,
            Value = "view",
            ServiceId = service.Id,
            ApiEndpoint = "/widgets/api/v1/widgets/{id}",
            HttpVerb = HttpVerbs.Get
        });
        db.SaveChanges();
    }

    [Theory]
    [InlineData("/widgets/api/v1/widgets/5")]
    [InlineData("/widgets/api/v1/widgets/5/")]
    [InlineData("/WIDGETS/api/v1/widgets/5")]
    public async Task MappedEndpoint_WithoutPermission_IsForbidden(string path)
    {
        var response = await SendAsync(HttpMethod.Get, path, "Permissions.Other.View");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task MappedEndpoint_WithPermission_IsNotForbidden()
    {
        var response = await SendAsync(HttpMethod.Get, "/widgets/api/v1/widgets/5", WidgetPermission);

        response.StatusCode.Should().NotBe(HttpStatusCode.Forbidden);
    }

    [Theory]
    [InlineData("GET", "/widgets/api/v1/widgets/5/parts")]
    [InlineData("POST", "/widgets/api/v1/widgets/5")]
    public async Task UnmappedEndpointOrVerb_PassesThrough(string method, string path)
    {
        var response = await SendAsync(new HttpMethod(method), path, "Permissions.Other.View");

        response.StatusCode.Should().NotBe(HttpStatusCode.Forbidden);
    }

    [Theory]
    [InlineData("/api/v1/users/{id}", "/api/v1/users/42", true)]
    [InlineData("/api/v1/users/{id}", "/api/v1/users/42/roles", false)]
    [InlineData("/api/v1/users/{id}/roles", "/api/v1/users/42/roles", true)]
    [InlineData("/api/v1/users", "/api/v1/users-archive", false)]
    public void ToPattern_MatchesWholeSegments(string endpoint, string path, bool expected)
    {
        PermissionVerificationMiddleware.ToPattern(endpoint).IsMatch(path).Should().Be(expected);
    }

    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, string permissions)
    {
        using var client = _factory.CreateClient();
        var request = new HttpRequestMessage(method, path);
        request.Headers.Add("X-Test-Roles", "User");
        request.Headers.Add("X-Test-Permissions", permissions);
        return await client.SendAsync(request, TestContext.Current.CancellationToken);
    }
}
