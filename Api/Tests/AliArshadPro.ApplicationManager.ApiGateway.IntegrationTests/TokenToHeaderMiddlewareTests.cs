using System.Net;
using System.Text.Json;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.ApiGateway.IntegrationTests;

public class TokenToHeaderMiddlewareTests : IClassFixture<ApiGatewayWebApplicationFactory>
{
    private readonly ApiGatewayWebApplicationFactory _factory;

    public TokenToHeaderMiddlewareTests(ApiGatewayWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task AuthenticatedRequest_AddsUserHeadersAndRemovesAuthorization()
    {
        using var client = _factory.CreateClient();

        var request = new HttpRequestMessage(HttpMethod.Get, "/__test/headers");
        request.Headers.Add("Authorization", "Bearer test");
        request.Headers.Add("TenantId", "tenant-123");
        request.Headers.Add("X-Test-User-Id", "user-123");
        request.Headers.Add("X-Test-User-Name", "Test User");
        request.Headers.Add("X-Test-User-Email", "test.user@example.com");
        request.Headers.Add("X-Test-Roles", "Admin,AliArshadPro.ApplicationManager");
        request.Headers.Add("X-Test-Permissions", "permissions.read,permissions.write");

        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var json = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var headers = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
        headers.Should().NotBeNull();

        headers!.Should().ContainKey("X-User-Id").WhoseValue.Should().Be("user-123");
        headers.Should().ContainKey("X-User-Name").WhoseValue.Should().Be("Test User");
        headers.Should().ContainKey("X-User-Email").WhoseValue.Should().Be("test.user@example.com");
        headers.Should().ContainKey("X-Tenant-Id").WhoseValue.Should().Be("tenant-123");
        headers.Should().ContainKey("X-User-Permissions");
        headers.Should().ContainKey("X-User-Permissions-List");
        headers.Should().ContainKey("X-User-Roles");
        headers.Should().ContainKey("X-Internal-Signature");
        headers.Should().NotContainKey("Authorization");
    }
}
