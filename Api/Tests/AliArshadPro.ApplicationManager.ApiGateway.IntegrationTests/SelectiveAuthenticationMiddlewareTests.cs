using System.Net;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.ApiGateway.IntegrationTests;

public class SelectiveAuthenticationMiddlewareTests : IClassFixture<ApiGatewayWebApplicationFactory>
{
    private readonly ApiGatewayWebApplicationFactory _factory;

    public SelectiveAuthenticationMiddlewareTests(ApiGatewayWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ProtectedPath_WithoutAuth_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();

        var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/proxy/refresh");
        request.Headers.Add("X-Test-Auth", "fail");
        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task OptionsRequest_IsNotBlockedByAuthMiddleware()
    {
        using var client = _factory.CreateClient();

        var request = new HttpRequestMessage(HttpMethod.Options, "/api/v1/proxy/refresh");
        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().NotBe(HttpStatusCode.Unauthorized);
    }
}
