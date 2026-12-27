using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Application.Proxy.Validators;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Proxy.Validators;

public class CreateProxyClusterRequestValidatorTests
{
    [Fact]
    public void Validate_MissingFields_ReturnsErrors()
    {
        var validator = new CreateProxyClusterRequestValidator();
        var request = new CreateClusterRequest
        {
            Name = "",
            DestinationAddress = ""
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().NotBeEmpty();
    }

    [Fact]
    public void Validate_ValidRequest_Passes()
    {
        var validator = new CreateProxyClusterRequestValidator();
        var request = new CreateClusterRequest
        {
            Name = "Cluster A",
            DestinationAddress = "https://service.local"
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }
}
