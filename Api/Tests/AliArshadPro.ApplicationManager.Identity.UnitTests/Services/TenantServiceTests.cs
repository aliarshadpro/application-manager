using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;

namespace AliArshadPro.ApplicationManager.Identity.UnitTests.Services;

public class TenantServiceTests
{
    [Fact]
    public void TenantId_ReturnsParsedHeaderValue()
    {
        var tenantId = Guid.NewGuid();
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["X-Tenant-Id"] = tenantId.ToString();

        var accessor = new Mock<IHttpContextAccessor>();
        accessor.SetupGet(a => a.HttpContext).Returns(httpContext);

        var service = new TenantService(accessor.Object);

        service.TenantId.Should().Be(tenantId);
    }

    [Fact]
    public void TenantId_ThrowsWhenMissingHeader()
    {
        var httpContext = new DefaultHttpContext();
        var accessor = new Mock<IHttpContextAccessor>();
        accessor.SetupGet(a => a.HttpContext).Returns(httpContext);

        var service = new TenantService(accessor.Object);

        var act = () => _ = service.TenantId;

        act.Should().Throw<NullReferenceException>();
    }

    [Fact]
    public void TenantId_ThrowsWhenHeaderInvalid()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["X-Tenant-Id"] = "not-a-guid";

        var accessor = new Mock<IHttpContextAccessor>();
        accessor.SetupGet(a => a.HttpContext).Returns(httpContext);

        var service = new TenantService(accessor.Object);

        var act = () => _ = service.TenantId;

        act.Should().Throw<NullReferenceException>();
    }
}
