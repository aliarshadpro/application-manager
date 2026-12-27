using AliArshadPro.ApplicationManager.Application.Users.Commands;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Users.Commands;

public class DeleteUserCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenUserNotFound_ReturnsFailure()
    {
        using var identity = TestIdentityFactory.Create();

        var handler = new DeleteUserCommandHandler(identity.UserManager);

        var response = await handler.Handle(new DeleteUserCommand(Guid.NewGuid()), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("User not found");
    }

    [Fact]
    public async Task Handle_WhenUserExists_DeletesUser()
    {
        using var identity = TestIdentityFactory.Create();
        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "user@example.com",
            UserName = "user",
            DisplayName = "User",
            TenantId = tenantId
        };
        var createResult = await identity.UserManager.CreateAsync(user, "Password1");
        createResult.Succeeded.Should().BeTrue();

        var handler = new DeleteUserCommandHandler(identity.UserManager);

        var response = await handler.Handle(new DeleteUserCommand(user.Id), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        identity.Context.ChangeTracker.Clear();
        var deleted = await identity.Context.Users.IgnoreQueryFilters().SingleAsync(u => u.Id == user.Id, TestContext.Current.CancellationToken);
        deleted.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_WhenDeleteFails_ReturnsFailure()
    {
        var user = new ApplicationUser { Id = Guid.NewGuid(), UserName = "user" };
        var userManagerMock = new Mock<UserManager<ApplicationUser>>(
            Mock.Of<IUserStore<ApplicationUser>>(),
            Mock.Of<IOptions<IdentityOptions>>(),
            Mock.Of<IPasswordHasher<ApplicationUser>>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            Mock.Of<ILookupNormalizer>(),
            new IdentityErrorDescriber(),
            Mock.Of<IServiceProvider>(),
            Mock.Of<ILogger<UserManager<ApplicationUser>>>());

        userManagerMock.Setup(x => x.FindByIdAsync(user.Id.ToString())).ReturnsAsync(user);
        userManagerMock.Setup(x => x.DeleteAsync(user))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "delete failed" }));

        var handler = new DeleteUserCommandHandler(userManagerMock.Object);

        var response = await handler.Handle(new DeleteUserCommand(user.Id), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("Failed to delete user");
        response.Errors.Should().Contain("delete failed");
    }
}
