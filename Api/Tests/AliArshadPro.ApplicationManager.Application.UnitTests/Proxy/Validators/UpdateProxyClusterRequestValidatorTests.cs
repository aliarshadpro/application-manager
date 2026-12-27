using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Application.Proxy.Validators;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Proxy.Validators;

public class UpdateProxyClusterRequestValidatorTests
{
    [Fact]
    public void Validate_MissingFields_ReturnsErrors()
    {
        var validator = new UpdateProxyClusterRequestValidator();
        var request = new UpdateClusterRequest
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
        var validator = new UpdateProxyClusterRequestValidator();
        var request = new UpdateClusterRequest
        {
            Name = "Cluster A",
            DestinationAddress = "https://service.local"
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }
}
