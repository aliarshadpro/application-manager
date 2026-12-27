using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Application.Users.Validators;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Users.Validators;

public class CreateUserRequestValidatorTests
{
    [Fact]
    public async Task Validate_MissingFields_ReturnsErrors()
    {
        var userManager = MockUserManager();
        var validator = new CreateUserRequestValidator(userManager.Object);
        var request = new CreateUserRequest
        {
            Email = "",
            UserName = "",
            Password = "",
            DisplayName = "",
            TenantId = Guid.Empty,
            RolesId = [],
            PermissionIds = []
        };

        var result = await validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Validate_DuplicateEmail_ReturnsError()
    {
        var userManager = MockUserManager();
        userManager.Setup(x => x.FindByEmailAsync("user@example.com"))
            .ReturnsAsync(new ApplicationUser { Id = Guid.NewGuid(), Email = "user@example.com" });

        var validator = new CreateUserRequestValidator(userManager.Object);
        var request = new CreateUserRequest
        {
            Email = "user@example.com",
            UserName = "user",
            Password = "Password1",
            DisplayName = "User",
            TenantId = Guid.NewGuid(),
            RolesId = [Guid.NewGuid()],
            PermissionIds = []
        };

        var result = await validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Email already exists");
    }

    [Fact]
    public async Task Validate_ValidRequest_Passes()
    {
        var userManager = MockUserManager();
        userManager.Setup(x => x.FindByEmailAsync(It.IsAny<string>())).ReturnsAsync((ApplicationUser)null!);
        userManager.Setup(x => x.FindByNameAsync(It.IsAny<string>())).ReturnsAsync((ApplicationUser)null!);

        var validator = new CreateUserRequestValidator(userManager.Object);
        var request = new CreateUserRequest
        {
            Email = "user@example.com",
            UserName = "user",
            Password = "Password1",
            DisplayName = "User",
            TenantId = Guid.NewGuid(),
            RolesId = [Guid.NewGuid()],
            PermissionIds = []
        };

        var result = await validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.IsValid.Should().BeTrue();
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
