using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Application.Users.Validators;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Users.Validators;

public class ChangePasswordRequestValidatorTests
{
    [Fact]
    public void Validate_InvalidRequest_ReturnsErrors()
    {
        var validator = new ChangePasswordRequestValidator();
        var request = new ChangePasswordRequest
        {
            OldPassword = "",
            NewPassword = "old",
            ConfirmPassword = ""
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().NotBeEmpty();
    }

    [Fact]
    public void Validate_ValidRequest_Passes()
    {
        var validator = new ChangePasswordRequestValidator();
        var request = new ChangePasswordRequest
        {
            OldPassword = "Old123",
            NewPassword = "New123",
            ConfirmPassword = "New123"
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }
}
