using System.Net;
using AliArshadPro.ApplicationManager.Common.Helpers;
using AliArshadPro.ApplicationManager.Testing;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.ApiGateway.IntegrationTests;

public class ProxyRefreshEndpointTests : IClassFixture<ApiGatewayWebApplicationFactory>
{
    private const string RefreshPath = "/api/v1/proxy/refresh";
    private readonly ApiGatewayWebApplicationFactory _factory;

    public ProxyRefreshEndpointTests(ApiGatewayWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Refresh_WithoutSignature_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.SendAsync(CreateAnonymousRequest(), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Refresh_WithValidInternalSignature_ReturnsNoContent()
    {
        using var client = _factory.CreateClient();
        var request = CreateAnonymousRequest();
        Sign(request, TestConfiguration.SignatureSecret, DateTimeOffset.UtcNow);

        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Refresh_WithForgedSignature_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();
        var request = CreateAnonymousRequest();
        Sign(request, "not-the-internal-secret", DateTimeOffset.UtcNow);

        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Refresh_WithExpiredSignature_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();
        var request = CreateAnonymousRequest();
        Sign(request, TestConfiguration.SignatureSecret,
            DateTimeOffset.UtcNow - GatewayIdentitySignature.MaxAge - TimeSpan.FromMinutes(1));

        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Refresh_AsAuthenticatedNonAdmin_ReturnsUnauthorized()
    {
        // The gateway signs every authenticated request itself, so that signature must not grant access
        using var client = _factory.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Post, RefreshPath);
        request.Headers.Add("X-Test-Roles", "User");

        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Refresh_AsAdmin_ReturnsNoContent()
    {
        using var client = _factory.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Post, RefreshPath);
        request.Headers.Add("X-Test-Roles", "Admin");

        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    private static HttpRequestMessage CreateAnonymousRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, RefreshPath);
        request.Headers.Add("X-Test-Auth", "fail");
        return request;
    }

    internal static void Sign(HttpRequestMessage request, string secret, DateTimeOffset signedAt)
    {
        var timestamp = GatewayIdentitySignature.CreateTimestamp(signedAt);
        request.Headers.Add(GatewayIdentitySignature.TimestampHeader, timestamp);
        request.Headers.Add(GatewayIdentitySignature.SignatureHeader,
            GatewayIdentitySignature.Compute(secret, timestamp, _ => null));
    }
}
