using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AliArshadPro.ApplicationManager.Identity.UnitTests.Services;

public class CurrentUserServiceTests
{
    [Fact]
    public void UserId_ReturnsNameIdentifier()
    {
        var userId = Guid.NewGuid();
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        ], "Test"));
        var accessor = CreateAccessor(principal);

        var service = new CurrentUserService(accessor.Object);

        service.UserId.Should().Be(userId);
        service.IsAuthenticated.Should().BeTrue();
    }

    [Fact]
    public void UserId_FallsBackToSubjectClaim()
    {
        var userId = Guid.NewGuid();
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(Claims.Subject, userId.ToString())
        ], "Test"));
        var accessor = CreateAccessor(principal);

        var service = new CurrentUserService(accessor.Object);

        service.UserId.Should().Be(userId);
        service.IsAuthenticated.Should().BeTrue();
    }

    [Fact]
    public void UserId_EmptyWhenNoClaims()
    {
        var accessor = CreateAccessor(new ClaimsPrincipal(new ClaimsIdentity()));

        var service = new CurrentUserService(accessor.Object);

        service.UserId.Should().Be(Guid.Empty);
        service.IsAuthenticated.Should().BeFalse();
    }

    [Fact]
    public void UserId_InvalidGuid_Throws()
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, "not-a-guid")
        ], "Test"));
        var accessor = CreateAccessor(principal);

        var service = new CurrentUserService(accessor.Object);

        var act = () => _ = service.UserId;

        act.Should().Throw<FormatException>();
    }

    private static Mock<IHttpContextAccessor> CreateAccessor(ClaimsPrincipal principal)
    {
        var httpContext = new DefaultHttpContext { User = principal };
        var accessor = new Mock<IHttpContextAccessor>();
        accessor.SetupGet(a => a.HttpContext).Returns(httpContext);
        return accessor;
    }
}
