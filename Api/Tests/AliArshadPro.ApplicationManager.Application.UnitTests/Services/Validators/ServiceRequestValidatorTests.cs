using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Application.Services.Validators;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Services.Validators;

public class ServiceRequestValidatorTests
{
    [Fact]
    public void CreateService_WhenMissingFields_ReturnsErrors()
    {
        var validator = new CreateServiceRequestValidator();
        var result = validator.Validate(new CreateServiceRequest { ApplicationId = Guid.Empty, Title = "" });

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void UpdateService_WhenMissingId_ReturnsError()
    {
        var validator = new UpdateServiceRequestValidator();
        var result = validator.Validate(new UpdateServiceRequest { Id = Guid.Empty, ApplicationId = Guid.NewGuid(), Title = "Service" });

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Service request ID is required.");
    }
}
