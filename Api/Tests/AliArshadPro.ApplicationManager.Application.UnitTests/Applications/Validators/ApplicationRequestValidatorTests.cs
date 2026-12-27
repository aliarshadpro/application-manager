using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Application.Applications.Validators;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Applications.Validators;

public class ApplicationRequestValidatorTests
{
    [Fact]
    public void CreateValidator_WhenTitleMissing_ReturnsError()
    {
        var validator = new CreateApplicationRequestValidator();
        var result = validator.Validate(new CreateApplicationRequest { Title = "" });

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Title is required.");
    }

    [Fact]
    public void CreateValidator_WhenTitleTooLong_ReturnsError()
    {
        var validator = new CreateApplicationRequestValidator();
        var request = new CreateApplicationRequest { Title = new string('a', 101) };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Title must not exceed 100 characters.");
    }

    [Fact]
    public void CreateValidator_WhenValid_ReturnsSuccess()
    {
        var validator = new CreateApplicationRequestValidator();
        var request = new CreateApplicationRequest { Title = "App" };

        validator.Validate(request).IsValid.Should().BeTrue();
    }

    [Fact]
    public void UpdateValidator_WhenIdMissing_ReturnsError()
    {
        var validator = new UpdateApplicationRequestValidator();
        var request = new UpdateApplicationRequest { Id = Guid.Empty, Title = "App" };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Id is required.");
    }
}
