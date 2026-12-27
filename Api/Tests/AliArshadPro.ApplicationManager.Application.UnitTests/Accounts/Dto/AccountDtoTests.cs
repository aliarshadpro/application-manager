using AliArshadPro.ApplicationManager.Application.Accounts.Dto;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Accounts.Dto;

public class AccountDtoTests
{
    [Fact]
    public void CanSetAndGet_AccountDtos()
    {
        var authRequest = new AuthenticationRequestDto { Username = "user", Password = "pass", DeviceIdentifier = "device" };
        authRequest.Username.Should().Be("user");

        var authResponse = new AuthenticationResponseDto
        {
            Id = 1,
            FullName = "User",
            Email = "user@example.com",
            Username = "user",
            Token = "token",
            ImageUrl = "img"
        };
        authResponse.Token.Should().Be("token");

        var forgotPassword = new ForgotPasswordRequestDto { Email = "user@example.com" };
        forgotPassword.Email.Should().Be("user@example.com");

        var profile = new GetProfileSettingsDto { Email = "user@example.com", GenderId = 2, MilitaryBranchId = 1, MilitaryStatusId = 2 };
        profile.GenderId.Should().Be(2);

        var userDetails = new GetUserDetailsResponseDto { Email = "user@example.com", FullName = "User" };
        userDetails.FullName.Should().Be("User");

        var militaryBranch = new MilitaryBranchDto { Id = 1, Name = "Branch" };
        militaryBranch.Name.Should().Be("Branch");

        var militaryStatus = new MilitaryStatusDto { Id = 1, Name = "Status" };
        militaryStatus.Id.Should().Be(1);

        var passwordReset = new PasswordResetRequestDto { OldPassword = "old", NewPassword = "new", ConfirmPassword = "new" };
        passwordReset.NewPassword.Should().Be("new");

        var registration = new RegistrationRequestDto { Email = "user@example.com", Password = "pass", FirstName = "First", LastName = "Last" };
        registration.FirstName.Should().Be("First");

        var resetPassword = new ResetPasswordRequestDto { Email = "user@example.com", Password = "pass", ConfirmPassword = "pass", Token = "token" };
        resetPassword.Token.Should().Be("token");

        var updateUser = new UpdateUserRequestDto
        {
            FirstName = "First",
            LastName = "Last",
            DateOfBirth = new DateTime(2000, 1, 1),
            PhoneNumber = "123",
            Address = "Addr",
            GenderId = 1,
            MilitaryBranchId = 2,
            MilitaryStatusId = 3
        };
        updateUser.LastName.Should().Be("Last");
    }
}
