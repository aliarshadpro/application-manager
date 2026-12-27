using System.Net;
using System.Text.Json;
using AliArshadPro.ApplicationManager.Common.Helpers;
using AliArshadPro.ApplicationManager.Testing;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Api.IntegrationTests.Middlewares;

public class InternalAuthenticationMiddlewareTests : IClassFixture<ApiWebApplicationFactory>
{
    private const string ProtectedPath = "/api/v1/roles?pageNumber=1&pageSize=25";
    private static readonly string UserRoles = JsonSerializer.Serialize(new[] { "User" });
    private readonly ApiWebApplicationFactory _factory;

    public InternalAuthenticationMiddlewareTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Request_WithValidSignature_IsAccepted()
    {
        using var client = _factory.CreateDefaultClient(new GatewaySignatureHandler());
        var request = CreateRequest();

        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().NotBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Request_WithoutSignature_IsRejected()
    {
        using var client = _factory.CreateClient();

        var response = await client.SendAsync(CreateRequest(), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Request_WithForgedSignature_IsRejected()
    {
        using var client = _factory.CreateDefaultClient(new GatewaySignatureHandler("not-the-gateway-secret"));

        var response = await client.SendAsync(CreateRequest(), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Request_WithRolesChangedAfterSigning_IsRejected()
    {
        using var client = _factory.CreateClient();
        var request = CreateRequest();
        Sign(request, DateTimeOffset.UtcNow);
        request.Headers.Remove("X-User-Roles");
        request.Headers.Add("X-User-Roles", JsonSerializer.Serialize(new[] { "Admin" }));

        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Request_WithExpiredTimestamp_IsRejected()
    {
        using var client = _factory.CreateClient();
        var request = CreateRequest();
        Sign(request, DateTimeOffset.UtcNow - GatewayIdentitySignature.MaxAge - TimeSpan.FromMinutes(1));

        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("/api/v1/connections")]
    [InlineData("/api/v1/roles/openapi")]
    [InlineData("/api/v1/scalar")]
    public async Task UnsignedRequest_ToPathOnlyContainingPublicWord_IsRejected(string path)
    {
        using var client = _factory.CreateClient();

        var response = await client.SendAsync(CreateRequest(path), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task UnsignedRequest_ToOpenApiDocument_IsAllowed()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/openapi/v1.json", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private static HttpRequestMessage CreateRequest(string path = ProtectedPath)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add("X-User-Id", "user-1");
        request.Headers.Add("X-User-Roles", UserRoles);
        request.Headers.Add("X-Test-User-Id", "user-1");
        return request;
    }

    private static void Sign(HttpRequestMessage request, DateTimeOffset signedAt)
    {
        var timestamp = GatewayIdentitySignature.CreateTimestamp(signedAt);
        request.Headers.Add(GatewayIdentitySignature.TimestampHeader, timestamp);
        request.Headers.Add(GatewayIdentitySignature.SignatureHeader, GatewayIdentitySignature.Compute(
            TestConfiguration.SignatureSecret, timestamp,
            header => request.Headers.TryGetValues(header, out var values) ? string.Join(",", values) : null));
    }
}
