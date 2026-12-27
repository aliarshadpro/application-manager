using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Users.Queries;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Users.Queries;

public class GetUserQueryHandlerTests
{
    [Fact]
    public async Task Handle_UserNotFound_ReturnsFailure()
    {
        using var identity = TestIdentityFactory.Create();

        var handler = new GetUserQueryHandler(
            identity.UserManager,
            identity.RoleManager,
            new UserMapper(),
            new RoleMapper(),
            new PermissionMapper());

        var response = await handler.Handle(new GetUserQuery(Guid.NewGuid()), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("User not found");
    }

    [Fact]
    public async Task Handle_UserFound_ReturnsRolesAndPermissions()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "user@example.com",
            UserName = "user",
            DisplayName = "User",
            TenantId = tenantId
        };

        (await identity.UserManager.CreateAsync(user, "Password1")).Succeeded.Should().BeTrue();

        var role = new ApplicationRole { Name = "Admin", NormalizedName = "ADMIN", TenantId = tenantId };
        (await identity.RoleManager.CreateAsync(role)).Succeeded.Should().BeTrue();
        (await identity.UserManager.AddToRoleAsync(user, "Admin")).Succeeded.Should().BeTrue();

        identity.Context.ChangeTracker.Clear();

        var handler = new GetUserQueryHandler(
            identity.UserManager,
            identity.RoleManager,
            new UserMapper(),
            new RoleMapper(),
            new PermissionMapper());

        var response = await handler.Handle(new GetUserQuery(user.Id), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.Roles.Should().ContainSingle(r => r.Name == "Admin");
        response.Result.Permissions.Should().BeEmpty();
    }
}
