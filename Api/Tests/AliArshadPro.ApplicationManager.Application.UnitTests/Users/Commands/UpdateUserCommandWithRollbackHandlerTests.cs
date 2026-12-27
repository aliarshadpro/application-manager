using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Users.Commands;
using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Common.Services.Transaction;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Users.Commands;

public class UpdateUserCommandWithRollbackHandlerTests
{
    [Fact]
    public async Task Handle_UserNotFound_ReturnsFailure()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = new UpdateUserRequest
        {
            Id = Guid.NewGuid(),
            Email = "user@example.com",
            UserName = "user",
            Password = "Password1",
            DisplayName = "User",
            TenantId = tenantId,
            RolesId = []
        };

        var handler = new UpdateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<UpdateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new UpdateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("User not found.");
    }

    [Fact]
    public async Task Handle_ValidRequest_UpdatesUser()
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

        var request = new UpdateUserRequest
        {
            Id = user.Id,
            Email = "updated@example.com",
            UserName = "updated-user",
            Password = "Password1",
            DisplayName = "Updated User",
            TenantId = tenantId,
            RolesId = []
        };

        var handler = new UpdateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<UpdateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new UpdateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        identity.Context.ChangeTracker.Clear();

        var updated = await identity.Context.Users.SingleAsync(u => u.Id == user.Id, TestContext.Current.CancellationToken);
        updated.Email.Should().Be("updated@example.com");
        updated.UserName.Should().Be("updated-user");
        updated.DisplayName.Should().Be("Updated User");
    }

    [Fact]
    public async Task Handle_TenantSubscriptionNotFound_ReturnsFailure()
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
        (await identity.UserManager.CreateAsync(user, "Password1")).Succeeded.Should().BeTrue();

        var request = new UpdateUserRequest
        {
            Id = user.Id,
            Email = "user@example.com",
            UserName = "user",
            Password = "Password1",
            DisplayName = "User",
            TenantId = tenantId,
            TenantSubscriptionId = Guid.NewGuid(),
            RolesId = []
        };

        var handler = new UpdateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<UpdateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new UpdateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("Selected tenant subscription was not found for this tenant.");
    }

    [Fact]
    public async Task Handle_MaxSeatsExceeded_ReturnsFailure()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            SubscriptionPlanId = Guid.NewGuid(),
            StartsAt = DateTime.UtcNow.AddDays(-1),
            MaxSeats = 1
        };
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        identity.Context.SubscriptionPlans.Add(new SubscriptionPlan { Id = subscription.SubscriptionPlanId, Title = "Plan" });
        identity.Context.TenantSubscriptions.Add(subscription);
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var otherUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "other@example.com",
            UserName = "other",
            DisplayName = "Other",
            TenantId = tenantId,
            TenantSubscriptionId = subscription.Id
        };
        (await identity.UserManager.CreateAsync(otherUser, "Password1")).Succeeded.Should().BeTrue();

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "user@example.com",
            UserName = "user",
            DisplayName = "User",
            TenantId = tenantId
        };
        (await identity.UserManager.CreateAsync(user, "Password1")).Succeeded.Should().BeTrue();

        var request = new UpdateUserRequest
        {
            Id = user.Id,
            Email = "user@example.com",
            UserName = "user",
            Password = "Password1",
            DisplayName = "User",
            TenantId = tenantId,
            TenantSubscriptionId = subscription.Id,
            RolesId = []
        };

        var handler = new UpdateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<UpdateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new UpdateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("Selected tenant subscription has no remaining seats.");
    }

    [Fact]
    public async Task Handle_UpdatesRolesAndPermissions()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });

        var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
        var service = new Service { Id = Guid.NewGuid(), ApplicationId = app.Id, Title = "Service" };
        var permission = new Permission
        {
            Id = Guid.NewGuid(),
            Name = "Read",
            Value = "permissions.read",
            ApiEndpoint = "/permissions",
            HttpVerb = HttpVerbs.Get,
            ServiceId = service.Id
        };
        identity.Context.Applications.Add(app);
        identity.Context.Services.Add(service);
        identity.Context.Permissions.Add(permission);

        var role = new ApplicationRole { Id = Guid.NewGuid(), Name = "Admin", TenantId = tenantId };
        (await identity.RoleManager.CreateAsync(role)).Succeeded.Should().BeTrue();
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "user@example.com",
            UserName = "user",
            DisplayName = "User",
            TenantId = tenantId
        };
        (await identity.UserManager.CreateAsync(user, "Password1")).Succeeded.Should().BeTrue();

        var request = new UpdateUserRequest
        {
            Id = user.Id,
            Email = "user@example.com",
            UserName = "user",
            Password = "Password1",
            DisplayName = "User",
            TenantId = tenantId,
            RolesId = [role.Id],
            PermissionIds = [permission.Id]
        };

        var handler = new UpdateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<UpdateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new UpdateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();

        var roles = await identity.UserManager.GetRolesAsync(user);
        roles.Should().Contain("Admin");

        identity.Context.ChangeTracker.Clear();
        var reloaded = await identity.Context.Users
            .Include(u => u.Permissions)
            .SingleAsync(u => u.Id == user.Id, TestContext.Current.CancellationToken);
        reloaded.Permissions.Should().ContainSingle(p => p.Id == permission.Id);
    }

    [Fact]
    public async Task Handle_WhenPermissionsMissing_ReturnsFailure()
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
        (await identity.UserManager.CreateAsync(user, "Password1")).Succeeded.Should().BeTrue();

        var request = new UpdateUserRequest
        {
            Id = user.Id,
            Email = "user@example.com",
            UserName = "user",
            Password = "Password1",
            DisplayName = "User",
            TenantId = tenantId,
            RolesId = [],
            PermissionIds = [Guid.NewGuid()]
        };

        var handler = new UpdateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<UpdateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new UpdateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Contain("Some permissions not found");
    }

    [Fact]
    public async Task Handle_WhenUpdateFails_ReturnsFailure()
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
        (await identity.UserManager.CreateAsync(user, "Password1")).Succeeded.Should().BeTrue();

        var request = new UpdateUserRequest
        {
            Id = user.Id,
            Email = "user@example.com",
            UserName = string.Empty,
            Password = "Password1",
            DisplayName = "User",
            TenantId = tenantId,
            RolesId = []
        };

        var handler = new UpdateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<UpdateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new UpdateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Handle_WhenRequestRolesEmpty_RemovesExistingRoles()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var role = new ApplicationRole { Id = Guid.NewGuid(), Name = "Admin", TenantId = tenantId };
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

        var request = new UpdateUserRequest
        {
            Id = user.Id,
            Email = "user@example.com",
            UserName = "user",
            Password = "Password1",
            DisplayName = "User",
            TenantId = tenantId,
            RolesId = [],
            PermissionIds = null
        };

        var handler = new UpdateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<UpdateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new UpdateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();

        var roles = await identity.UserManager.GetRolesAsync(user);
        roles.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_NoPermissionsSpecified_ClearsExistingPermissions()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });

        var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
        var service = new Service { Id = Guid.NewGuid(), ApplicationId = app.Id, Title = "Service" };
        var permission = new Permission
        {
            Id = Guid.NewGuid(),
            Name = "Read",
            Value = "permissions.read",
            ApiEndpoint = "/permissions",
            HttpVerb = HttpVerbs.Get,
            ServiceId = service.Id
        };
        identity.Context.Applications.Add(app);
        identity.Context.Services.Add(service);
        identity.Context.Permissions.Add(permission);
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "user@example.com",
            UserName = "user",
            DisplayName = "User",
            TenantId = tenantId
        };
        (await identity.UserManager.CreateAsync(user, "Password1")).Succeeded.Should().BeTrue();

        var trackedUser = await identity.Context.Users.Include(u => u.Permissions).SingleAsync(u => u.Id == user.Id, TestContext.Current.CancellationToken);
        trackedUser.Permissions.Add(permission);
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = new UpdateUserRequest
        {
            Id = user.Id,
            Email = "user@example.com",
            UserName = "user",
            Password = "Password1",
            DisplayName = "User",
            TenantId = tenantId,
            RolesId = [],
            PermissionIds = null
        };

        var handler = new UpdateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<UpdateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new UpdateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();

        identity.Context.ChangeTracker.Clear();
        var reloaded = await identity.Context.Users.Include(u => u.Permissions).SingleAsync(u => u.Id == user.Id, TestContext.Current.CancellationToken);
        reloaded.Permissions.Should().BeEmpty();
    }

    [Fact]
    public async Task ExecuteCommand_RegistersRollbackActions_AllowsManualRollback()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var role = new ApplicationRole { Id = Guid.NewGuid(), Name = "Admin", TenantId = tenantId };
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

        var request = new UpdateUserRequest
        {
            Id = user.Id,
            Email = "updated@example.com",
            UserName = "updated",
            Password = "Password1",
            DisplayName = "Updated",
            TenantId = tenantId,
            RolesId = [],
            PermissionIds = null
        };

        var handler = new TestableUpdateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<UpdateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        using var rollbackContext = new RollbackContext(NullLogger<RollbackContext>.Instance);
        var response = await handler.ExecuteAsync(new UpdateUserCommandWithRollback(request), rollbackContext, TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();

        await rollbackContext.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

        var roles = await identity.UserManager.GetRolesAsync(user);
        roles.Should().Contain("Admin");
        var reloaded = await identity.Context.Users.SingleAsync(u => u.Id == user.Id, TestContext.Current.CancellationToken);
        reloaded.Email.Should().Be("user@example.com");
        reloaded.UserName.Should().Be("user");
    }

    private sealed class TestTenantService(Guid tenantId) : ITenantService
    {
        public Guid TenantId => tenantId;
    }

    private sealed class TestableUpdateUserCommandWithRollbackHandler(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        ApplicationDbContext context,
        ITenantService tenantService,
        UserMapper userMapper,
        ILogger<UpdateUserCommandWithRollbackHandler> logger,
        ILoggerFactory loggerFactory)
        : UpdateUserCommandWithRollbackHandler(userManager, roleManager, context, tenantService, userMapper, logger, loggerFactory)
    {
        public Task<Response<UserDto>> ExecuteAsync(UpdateUserCommandWithRollback request, RollbackContext rollbackContext, CancellationToken cancellationToken)
        {
            return base.ExecuteCommandAsync(request, rollbackContext, cancellationToken);
        }
    }
}
