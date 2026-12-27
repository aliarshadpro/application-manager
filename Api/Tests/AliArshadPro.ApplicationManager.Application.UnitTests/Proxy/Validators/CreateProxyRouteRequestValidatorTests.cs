using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Application.Proxy.Validators;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Proxy.Validators;

public class CreateProxyRouteRequestValidatorTests
{
    [Fact]
    public void Validate_MissingFields_ReturnsErrors()
    {
        var validator = new CreateProxyRouteRequestValidator();
        var request = new CreateProxyRouteRequest
        {
            RouteKey = "",
            ClusterId = Guid.Empty,
            MatchPath = ""
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().NotBeEmpty();
    }

    [Fact]
    public void Validate_ValidRequest_Passes()
    {
        var validator = new CreateProxyRouteRequestValidator();
        var request = new CreateProxyRouteRequest
        {
            RouteKey = "route-key",
            ClusterId = Guid.NewGuid(),
            MatchPath = "/api/test"
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }
}
