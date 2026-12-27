using System.Security.Claims;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Identity.Permissions.Handlers;
using AliArshadPro.ApplicationManager.Identity.Permissions.Requirements;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace AliArshadPro.ApplicationManager.Identity.UnitTests.Permissions;

public class PermissionAuthorizationHandlerTests
{
    [Fact]
    public async Task HandleRequirementAsync_DirectPermissionClaim_Succeeds()
    {
        var handler = new PermissionAuthorizationHandler(MockUserManager().Object, MockRoleManager().Object);
        var requirement = new PermissionRequirement("Permissions.Users.Read");
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim("permission", "Permissions.Users.Read")
        ], "Test"));

        var context = new AuthorizationHandlerContext([requirement], principal, null);

        await handler.HandleAsync(context);

        context.HasSucceeded.Should().BeTrue();
    }

    [Fact]
    public async Task HandleRequirementAsync_CsvPermissionsClaim_Succeeds()
    {
        var handler = new PermissionAuthorizationHandler(MockUserManager().Object, MockRoleManager().Object);
        var requirement = new PermissionRequirement("Permissions.Users.Read");
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(CustomClaimTypes.Permissions, "Permissions.Users.Write, Permissions.Users.Read")
        ], "Test"));

        var context = new AuthorizationHandlerContext([requirement], principal, null);

        await handler.HandleAsync(context);

        context.HasSucceeded.Should().BeTrue();
    }

    [Fact]
    public async Task HandleRequirementAsync_AdminRole_Succeeds()
    {
        var handler = new PermissionAuthorizationHandler(MockUserManager().Object, MockRoleManager().Object);
        var requirement = new PermissionRequirement("Permissions.Users.Read");
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Role, "Admin")
        ], "Test"));

        var context = new AuthorizationHandlerContext([requirement], principal, null);

        await handler.HandleAsync(context);

        context.HasSucceeded.Should().BeTrue();
    }

    [Fact]
    public async Task HandleRequirementAsync_SuperRole_Succeeds()
    {
        var handler = new PermissionAuthorizationHandler(MockUserManager().Object, MockRoleManager().Object);
        var requirement = new PermissionRequirement("Permissions.Users.Read");
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Role, "Super Role")
        ], "Test"));

        var context = new AuthorizationHandlerContext([requirement], principal, null);

        await handler.HandleAsync(context);

        context.HasSucceeded.Should().BeTrue();
    }

    [Fact]
    public async Task HandleRequirementAsync_RolePermissionClaim_Succeeds()
    {
        var role = new ApplicationRole { Name = "Managers" };
        var user = new ApplicationUser { Id = Guid.NewGuid() };
        var requirement = new PermissionRequirement("Permissions.Users.Read");

        var userManager = MockUserManager();
        userManager
            .Setup(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync(user);
        userManager
            .Setup(m => m.GetRolesAsync(user))
            .ReturnsAsync(["Managers"]);

        var roleManager = MockRoleManager();
        roleManager.SetupGet(rm => rm.Roles).Returns(new List<ApplicationRole> { role }.AsQueryable());
        roleManager
            .Setup(rm => rm.GetClaimsAsync(role))
            .ReturnsAsync([
                new Claim(CustomClaimTypes.Permissions, "Permissions.Users.Read", ClaimValueTypes.String, "LOCAL AUTHORITY")
            ]);

        var handler = new PermissionAuthorizationHandler(userManager.Object, roleManager.Object);
        var principal = new ClaimsPrincipal(new ClaimsIdentity([], "Test"));
        var context = new AuthorizationHandlerContext([requirement], principal, null);

        await handler.HandleAsync(context);

        context.HasSucceeded.Should().BeTrue();
    }

    [Fact]
    public async Task HandleRequirementAsync_WhenUserNotFound_DoesNotSucceed()
    {
        var requirement = new PermissionRequirement("Permissions.Users.Read");
        var userManager = MockUserManager();
        userManager
            .Setup(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync((ApplicationUser?)null);

        var roleManager = MockRoleManager();

        var handler = new PermissionAuthorizationHandler(userManager.Object, roleManager.Object);
        var principal = new ClaimsPrincipal(new ClaimsIdentity([], "Test"));
        var context = new AuthorizationHandlerContext([requirement], principal, null);

        await handler.HandleAsync(context);

        context.HasSucceeded.Should().BeFalse();
    }

    [Fact]
    public async Task HandleRequirementAsync_RolePermissionWrongIssuer_DoesNotSucceed()
    {
        var role = new ApplicationRole { Name = "Managers" };
        var user = new ApplicationUser { Id = Guid.NewGuid() };
        var requirement = new PermissionRequirement("Permissions.Users.Read");

        var userManager = MockUserManager();
        userManager
            .Setup(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync(user);
        userManager
            .Setup(m => m.GetRolesAsync(user))
            .ReturnsAsync(["Managers"]);

        var roleManager = MockRoleManager();
        roleManager.SetupGet(rm => rm.Roles).Returns(new List<ApplicationRole> { role }.AsQueryable());
        roleManager
            .Setup(rm => rm.GetClaimsAsync(role))
            .ReturnsAsync([
                new Claim(CustomClaimTypes.Permissions, "Permissions.Users.Read", ClaimValueTypes.String, "OTHER")
            ]);

        var handler = new PermissionAuthorizationHandler(userManager.Object, roleManager.Object);
        var principal = new ClaimsPrincipal(new ClaimsIdentity([], "Test"));
        var context = new AuthorizationHandlerContext([requirement], principal, null);

        await handler.HandleAsync(context);

        context.HasSucceeded.Should().BeFalse();
    }

    private static Mock<UserManager<ApplicationUser>> MockUserManager()
    {
        return new Mock<UserManager<ApplicationUser>>(
            Mock.Of<IUserStore<ApplicationUser>>(),
            null!, null!, null!, null!, null!, null!, null!, null!);
    }

    private static Mock<RoleManager<ApplicationRole>> MockRoleManager()
    {
        return new Mock<RoleManager<ApplicationRole>>(
            Mock.Of<IRoleStore<ApplicationRole>>(),
            Array.Empty<IRoleValidator<ApplicationRole>>(),
            Mock.Of<ILookupNormalizer>(),
            new IdentityErrorDescriber(),
            null!);
    }
}
