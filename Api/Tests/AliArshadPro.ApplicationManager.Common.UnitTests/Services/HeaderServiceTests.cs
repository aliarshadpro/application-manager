using System.Security.Claims;
using AliArshadPro.ApplicationManager.Common.Services.Headers;
using FluentAssertions;
using Microsoft.AspNetCore.Http;

namespace AliArshadPro.ApplicationManager.Common.UnitTests.Services;

public class HeaderServiceTests
{
    [Fact]
    public void GetUserName_ReturnsIdentityName_WhenAvailable()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, "Jane Doe")
        ], "Test"));

        var service = new HeaderService(new HttpContextAccessor { HttpContext = httpContext });

        service.GetUserName().Should().Be("Jane Doe");
    }

    [Fact]
    public void GetUserName_ReturnsAdmin_WhenNoIdentity()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.User = new ClaimsPrincipal(new ClaimsIdentity());

        var service = new HeaderService(new HttpContextAccessor { HttpContext = httpContext });

        service.GetUserName().Should().Be("Admin");
    }

    [Fact]
    public void GetUserId_ReturnsNameClaimGuid()
    {
        var userId = Guid.NewGuid();
        var httpContext = new DefaultHttpContext();
        httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim("name", userId.ToString())
        ], "Test"));

        var service = new HeaderService(new HttpContextAccessor { HttpContext = httpContext });

        service.GetUserId().Should().Be(userId);
    }

    [Fact]
    public void TenantId_SetAndGet_ReturnsSameValue()
    {
        var tenantId = Guid.NewGuid();
        var service = new HeaderService(new HttpContextAccessor());

        service.SetTenantId(tenantId);

        service.GetTenantId().Should().Be(tenantId);
    }
}
