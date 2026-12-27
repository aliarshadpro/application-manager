using AliArshadPro.ApplicationManager.Application.CurrentUsers;
using AliArshadPro.ApplicationManager.Application.Users.Commands;
using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Users.Commands;

public class ChangePasswordCommandHandlerTests
{
    [Fact]
    public async Task Handle_UserNotFound_ReturnsUnauthorized()
    {
        var userManager = MockUserManager();
        var loggedInUserService = new Mock<ILoggedInUserService>();
        loggedInUserService.Setup(x => x.GetCurrentUserAsync()).ReturnsAsync((ApplicationUser)null!);

        var handler = new ChangePasswordCommandHandler(userManager.Object, loggedInUserService.Object);

        var request = new ChangePasswordRequest
        {
            OldPassword = "OldPass1",
            NewPassword = "NewPass1",
            ConfirmPassword = "NewPass1"
        };

        var response = await handler.Handle(new ChangePasswordCommand(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("Un Authorized");
    }

    [Fact]
    public async Task Handle_OldPasswordMismatch_ReturnsFailure()
    {
        var user = new ApplicationUser { Id = Guid.NewGuid(), UserName = "user" };
        var userManager = MockUserManager();
        userManager.Setup(x => x.CheckPasswordAsync(user, "OldPass1")).ReturnsAsync(false);

        var loggedInUserService = new Mock<ILoggedInUserService>();
        loggedInUserService.Setup(x => x.GetCurrentUserAsync()).ReturnsAsync(user);

        var handler = new ChangePasswordCommandHandler(userManager.Object, loggedInUserService.Object);

        var request = new ChangePasswordRequest
        {
            OldPassword = "OldPass1",
            NewPassword = "NewPass1",
            ConfirmPassword = "NewPass1"
        };

        var response = await handler.Handle(new ChangePasswordCommand(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("Mismatched Old Password");
    }

    [Fact]
    public async Task Handle_ValidRequest_ReturnsSuccess()
    {
        var user = new ApplicationUser { Id = Guid.NewGuid(), UserName = "user" };
        var userManager = MockUserManager();
        userManager.Setup(x => x.CheckPasswordAsync(user, "OldPass1")).ReturnsAsync(true);
        userManager.Setup(x => x.ChangePasswordAsync(user, "OldPass1", "NewPass1"))
            .ReturnsAsync(IdentityResult.Success);

        var loggedInUserService = new Mock<ILoggedInUserService>();
        loggedInUserService.Setup(x => x.GetCurrentUserAsync()).ReturnsAsync(user);

        var handler = new ChangePasswordCommandHandler(userManager.Object, loggedInUserService.Object);

        var request = new ChangePasswordRequest
        {
            OldPassword = "OldPass1",
            NewPassword = "NewPass1",
            ConfirmPassword = "NewPass1"
        };

        var response = await handler.Handle(new ChangePasswordCommand(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Message.Should().Be("Password Changed Successfully");
    }

    private static Mock<UserManager<ApplicationUser>> MockUserManager()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        return new Mock<UserManager<ApplicationUser>>(
            store.Object,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!);
    }
}
