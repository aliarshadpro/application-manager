using AliArshadPro.ApplicationManager.Identity.Permissions.Providers;
using AliArshadPro.ApplicationManager.Identity.Permissions.Requirements;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace AliArshadPro.ApplicationManager.Identity.UnitTests.Permissions;

public class PermissionPolicyProviderTests
{
    [Fact]
    public async Task GetPolicyAsync_PermissionsPolicy_ReturnsRequirement()
    {
        var options = Options.Create(new AuthorizationOptions());
        var provider = new PermissionPolicyProvider(options);

        var policy = await provider.GetPolicyAsync("Permissions.Users.Read");

        policy.Should().NotBeNull();
        var requirement = policy!.Requirements.OfType<PermissionRequirement>().Single();
        requirement.Permission.Should().Be("Permissions.Users.Read");
    }

    [Fact]
    public async Task GetPolicyAsync_NonPermissionPolicy_UsesFallback()
    {
        var authOptions = new AuthorizationOptions();
        authOptions.AddPolicy("CustomPolicy", policy => policy.RequireAssertion(_ => true));
        var options = Options.Create(authOptions);
        var provider = new PermissionPolicyProvider(options);

        var policy = await provider.GetPolicyAsync("CustomPolicy");

        policy.Should().NotBeNull();
        policy!.Requirements.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetDefaultPolicyAsync_DelegatesToFallback()
    {
        var authOptions = new AuthorizationOptions();
        authOptions.DefaultPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
        var options = Options.Create(authOptions);
        var provider = new PermissionPolicyProvider(options);

        var policy = await provider.GetDefaultPolicyAsync();

        policy.Should().NotBeNull();
        policy.Requirements.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetFallbackPolicyAsync_DelegatesToFallback()
    {
        var authOptions = new AuthorizationOptions();
        authOptions.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAssertion(_ => true).Build();
        var options = Options.Create(authOptions);
        var provider = new PermissionPolicyProvider(options);

        var policy = await provider.GetFallbackPolicyAsync();

        policy.Should().NotBeNull();
        policy!.Requirements.Should().NotBeEmpty();
    }
}
