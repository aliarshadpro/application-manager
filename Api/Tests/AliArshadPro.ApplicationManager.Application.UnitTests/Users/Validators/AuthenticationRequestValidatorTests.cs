using AliArshadPro.ApplicationManager.Application.Accounts.Dto;
using AliArshadPro.ApplicationManager.Application.Users.Validators;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Users.Validators;

public class AuthenticationRequestValidatorTests
{
    [Fact]
    public void Validate_MissingFields_ReturnsErrors()
    {
        var validator = new AuthenticationRequestValidator();
        var request = new AuthenticationRequestDto
        {
            Username = "",
            Password = ""
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().NotBeEmpty();
    }

    [Fact]
    public void Validate_ValidRequest_Passes()
    {
        var validator = new AuthenticationRequestValidator();
        var request = new AuthenticationRequestDto
        {
            Username = "user",
            Password = "password"
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }
}
