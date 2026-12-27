using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AliArshadPro.ApplicationManager.Testing;

public sealed class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string DefaultUserId = "test-user";
    public const string DefaultUserName = "test-user";
    public const string DefaultEmail = "test-user@example.com";

    public TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        System.Text.Encodings.Web.UrlEncoder encoder,
#pragma warning disable CS0618
        ISystemClock clock)
        : base(options, logger, encoder, clock)
#pragma warning restore CS0618
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var mode = Request.Headers["X-Test-Auth"].ToString();
        if (string.Equals(mode, "fail", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(AuthenticateResult.Fail("Test auth failure"));
        }

        var userId = Request.Headers["X-Test-User-Id"].ToString();
        if (string.IsNullOrWhiteSpace(userId)) userId = DefaultUserId;

        var userName = Request.Headers["X-Test-User-Name"].ToString();
        if (string.IsNullOrWhiteSpace(userName)) userName = DefaultUserName;

        var email = Request.Headers["X-Test-User-Email"].ToString();
        if (string.IsNullOrWhiteSpace(email)) email = DefaultEmail;

        var rolesHeader = Request.Headers["X-Test-Roles"].ToString();
        var permissionsHeader = Request.Headers["X-Test-Permissions"].ToString();

        var roles = string.IsNullOrWhiteSpace(rolesHeader)
            ? new[] { "Admin" }
            : rolesHeader.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var permissions = string.IsNullOrWhiteSpace(permissionsHeader)
            ? new[] { "permissions.read", "permissions.write" }
            : permissionsHeader.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Name, userName),
            new("name", userName),
            new(ClaimTypes.Email, email),
            new("permissions_list", JsonSerializer.Serialize(permissions))
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        claims.AddRange(permissions.Select(permission => new Claim("permission", permission)));
        claims.AddRange(permissions.Select(permission => new Claim("permissions", permission)));

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
