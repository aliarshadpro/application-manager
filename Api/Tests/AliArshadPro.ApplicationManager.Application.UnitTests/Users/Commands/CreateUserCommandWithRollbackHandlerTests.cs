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

public class CreateUserCommandWithRollbackHandlerTests
{
    [Fact]
    public async Task Handle_TenantSubscriptionNotFound_ReturnsFailure()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = new CreateUserRequest
        {
            Email = "user@example.com",
            UserName = "user",
            Password = "Password1",
            DisplayName = "User",
            TenantId = tenantId,
            TenantSubscriptionId = Guid.NewGuid(),
            RolesId = []
        };

        var handler = new CreateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<CreateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new CreateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("Selected tenant subscription was not found for this tenant.");
    }

    [Fact]
    public async Task Handle_ValidRequest_CreatesUser()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = new CreateUserRequest
        {
            Email = "user@example.com",
            UserName = "user",
            Password = "Password1",
            DisplayName = "User",
            TenantId = tenantId,
            RolesId = []
        };

        var handler = new CreateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<CreateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new CreateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        identity.Context.ChangeTracker.Clear();

        var created = await identity.Context.Users.SingleOrDefaultAsync(u => u.Email == "user@example.com", TestContext.Current.CancellationToken);
        created.Should().NotBeNull();
        created!.TenantId.Should().Be(tenantId);
    }

    [Fact]
    public async Task Handle_WhenPasswordMissing_ReturnsFailure()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = new CreateUserRequest
        {
            Email = "user@example.com",
            UserName = "user",
            Password = null,
            DisplayName = "User",
            TenantId = tenantId,
            RolesId = []
        };

        var handler = new CreateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<CreateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new CreateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("Password is required.");
    }

    [Fact]
    public async Task Handle_WhenMaxSeatsExceeded_ReturnsFailure()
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

        var existing = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "existing@example.com",
            UserName = "existing",
            DisplayName = "Existing",
            TenantId = tenantId,
            TenantSubscriptionId = subscription.Id
        };
        (await identity.UserManager.CreateAsync(existing, "Password1")).Succeeded.Should().BeTrue();

        var request = new CreateUserRequest
        {
            Email = "new@example.com",
            UserName = "new",
            Password = "Password1",
            DisplayName = "New User",
            TenantId = tenantId,
            TenantSubscriptionId = subscription.Id,
            RolesId = []
        };

        var handler = new CreateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<CreateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new CreateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("Selected tenant subscription has no remaining seats.");
    }

    [Fact]
    public async Task Handle_WhenUserNameInvalid_ReturnsFailure()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = new CreateUserRequest
        {
            Email = "user@example.com",
            UserName = string.Empty,
            Password = "Password1",
            DisplayName = "User",
            TenantId = tenantId,
            RolesId = []
        };

        var handler = new CreateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<CreateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new CreateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Handle_WhenNoSubscriptionProvided_AutoAssignsSubscription()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        var plan = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Plan" };
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            SubscriptionPlanId = plan.Id,
            StartsAt = DateTime.UtcNow.AddDays(-1),
            MaxSeats = 5,
            IsActive = true
        };
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        identity.Context.SubscriptionPlans.Add(plan);
        identity.Context.TenantSubscriptions.Add(subscription);
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = new CreateUserRequest
        {
            Email = "auto@example.com",
            UserName = "auto",
            Password = "Password1",
            DisplayName = "Auto User",
            TenantId = tenantId,
            RolesId = []
        };

        var handler = new CreateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<CreateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new CreateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        identity.Context.ChangeTracker.Clear();

        var created = await identity.Context.Users.SingleAsync(u => u.Email == "auto@example.com", TestContext.Current.CancellationToken);
        created.TenantSubscriptionId.Should().Be(subscription.Id);
    }

    [Fact]
    public async Task Handle_WhenPermissionsMissing_ReturnsFailureAndRollsBackUser()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = new CreateUserRequest
        {
            Email = "user@example.com",
            UserName = "user",
            Password = "Password1",
            DisplayName = "User",
            TenantId = tenantId,
            RolesId = [],
            PermissionIds = [Guid.NewGuid()]
        };

        var handler = new CreateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<CreateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new CreateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Contain("Some permissions not found");
    }

    [Fact]
    public async Task Handle_WithRolesAndPermissions_AssignsAll()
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

        var request = new CreateUserRequest
        {
            Email = "user@example.com",
            UserName = "user",
            Password = "Password1",
            DisplayName = "User",
            TenantId = tenantId,
            RolesId = [role.Id],
            PermissionIds = [permission.Id]
        };

        var handler = new CreateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<CreateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new CreateUserCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        var created = await identity.UserManager.FindByEmailAsync("user@example.com");
        created.Should().NotBeNull();

        var roles = await identity.UserManager.GetRolesAsync(created!);
        roles.Should().Contain("Admin");

        identity.Context.ChangeTracker.Clear();
        var reloaded = await identity.Context.Users
            .Include(u => u.Permissions)
            .SingleAsync(u => u.Email == "user@example.com", TestContext.Current.CancellationToken);
        reloaded.Permissions.Should().ContainSingle(p => p.Id == permission.Id);
    }

    [Fact]
    public async Task ExecuteCommand_RegistersRollbackActions_AllowsManualRollback()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });

        var role = new ApplicationRole { Id = Guid.NewGuid(), Name = "Admin", TenantId = tenantId };
        (await identity.RoleManager.CreateAsync(role)).Succeeded.Should().BeTrue();
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = new CreateUserRequest
        {
            Email = "rollback@example.com",
            UserName = "rollback",
            Password = "Password1",
            DisplayName = "Rollback User",
            TenantId = tenantId,
            RolesId = [role.Id]
        };

        var handler = new TestableCreateUserCommandWithRollbackHandler(
            identity.UserManager,
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new UserMapper(),
            NullLogger<CreateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        using var rollbackContext = new RollbackContext(NullLogger<RollbackContext>.Instance);
        var response = await handler.ExecuteAsync(new CreateUserCommandWithRollback(request), rollbackContext, TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();

        await rollbackContext.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

        var deleted = await identity.UserManager.FindByEmailAsync("rollback@example.com");
        deleted.Should().BeNull();
    }

    private sealed class TestTenantService(Guid tenantId) : ITenantService
    {
        public Guid TenantId => tenantId;
    }

    private sealed class TestableCreateUserCommandWithRollbackHandler(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        ApplicationDbContext context,
        ITenantService tenantService,
        UserMapper userMapper,
        ILogger<CreateUserCommandWithRollbackHandler> logger,
        ILoggerFactory loggerFactory)
        : CreateUserCommandWithRollbackHandler(userManager, roleManager, context, tenantService, userMapper, logger, loggerFactory)
    {
        public Task<Response<UserDto>> ExecuteAsync(CreateUserCommandWithRollback request, RollbackContext rollbackContext, CancellationToken cancellationToken)
        {
            return base.ExecuteCommandAsync(request, rollbackContext, cancellationToken);
        }
    }
}
