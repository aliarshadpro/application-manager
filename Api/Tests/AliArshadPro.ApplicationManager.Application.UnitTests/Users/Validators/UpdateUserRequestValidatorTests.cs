using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Application.Users.Validators;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Users.Validators;

public class UpdateUserRequestValidatorTests
{
    [Fact]
    public async Task Validate_MissingFields_ReturnsErrors()
    {
        var userManager = MockUserManager();
        var validator = new UpdateUserRequestValidator(userManager.Object);
        var request = new UpdateUserRequest
        {
            Id = Guid.Empty,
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
    public async Task Validate_SameUserEmail_AllowsUpdate()
    {
        var userId = Guid.NewGuid();
        var userManager = MockUserManager();
        userManager.Setup(x => x.FindByEmailAsync("user@example.com"))
            .ReturnsAsync(new ApplicationUser { Id = userId, Email = "user@example.com" });
        userManager.Setup(x => x.FindByNameAsync("user"))
            .ReturnsAsync(new ApplicationUser { Id = userId, UserName = "user" });

        var validator = new UpdateUserRequestValidator(userManager.Object);
        var request = new UpdateUserRequest
        {
            Id = userId,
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

    [Fact]
    public async Task Validate_DuplicateUserName_ReturnsError()
    {
        var userManager = MockUserManager();
        userManager.Setup(x => x.FindByNameAsync("user"))
            .ReturnsAsync(new ApplicationUser { Id = Guid.NewGuid(), UserName = "user" });

        var validator = new UpdateUserRequestValidator(userManager.Object);
        var request = new UpdateUserRequest
        {
            Id = Guid.NewGuid(),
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
        result.Errors.Should().Contain(e => e.ErrorMessage == "Username already exists");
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
