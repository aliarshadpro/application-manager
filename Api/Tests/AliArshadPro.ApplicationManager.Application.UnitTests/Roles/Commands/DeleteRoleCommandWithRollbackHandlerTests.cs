using AliArshadPro.ApplicationManager.Application.Roles.Commands;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Roles.Commands;

public class DeleteRoleCommandWithRollbackHandlerTests
{
    [Fact]
    public async Task Handle_WhenRoleNotFound_ReturnsFailure()
    {
        using var identity = TestIdentityFactory.Create();

        var handler = new DeleteRoleCommandWithRollbackHandler(
            identity.RoleManager,
            identity.Context,
            NullLogger<DeleteRoleCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new DeleteRoleCommandWithRollback(Guid.NewGuid()), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("Role not found.");
    }

    [Fact]
    public async Task Handle_WhenRoleHasUsers_ReturnsFailure()
    {
        using var identity = TestIdentityFactory.Create();
        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var role = new ApplicationRole { Id = Guid.NewGuid(), Name = "Role", TenantId = tenantId };
        (await identity.RoleManager.CreateAsync(role)).Succeeded.Should().BeTrue();

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "user@example.com",
            UserName = "user",
            DisplayName = "User",
            TenantId = tenantId
        };
        (await identity.UserManager.CreateAsync(user, "Password1")).Succeeded.Should().BeTrue();
        (await identity.UserManager.AddToRoleAsync(user, role.Name!)).Succeeded.Should().BeTrue();

        var handler = new DeleteRoleCommandWithRollbackHandler(
            identity.RoleManager,
            identity.Context,
            NullLogger<DeleteRoleCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new DeleteRoleCommandWithRollback(role.Id), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Contain("users are currently assigned");
    }

    [Fact]
    public async Task Handle_WhenRoleHasNoUsers_DeletesRole()
    {
        using var identity = TestIdentityFactory.Create();
        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var role = new ApplicationRole { Id = Guid.NewGuid(), Name = "Role", TenantId = tenantId };
        (await identity.RoleManager.CreateAsync(role)).Succeeded.Should().BeTrue();

        var handler = new DeleteRoleCommandWithRollbackHandler(
            identity.RoleManager,
            identity.Context,
            NullLogger<DeleteRoleCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new DeleteRoleCommandWithRollback(role.Id), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        var deleted = await identity.Context.Roles.SingleOrDefaultAsync(r => r.Id == role.Id, TestContext.Current.CancellationToken);
        deleted.Should().BeNull();
    }
}
