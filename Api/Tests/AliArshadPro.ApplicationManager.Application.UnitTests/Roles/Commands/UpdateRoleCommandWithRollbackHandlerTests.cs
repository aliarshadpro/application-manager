using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Roles.Commands;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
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

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Roles.Commands;

public class UpdateRoleCommandWithRollbackHandlerTests
{
    [Fact]
    public async Task Handle_WhenRoleNotFound_ReturnsFailure()
    {
        using var identity = TestIdentityFactory.Create();
        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new UpdateRoleCommandWithRollbackHandler(
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new RoleMapper(),
            NullLogger<UpdateRoleCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var request = new UpdateRoleRequest { Id = Guid.NewGuid(), Name = "Updated", PermissionIds = [] };
        var response = await handler.Handle(new UpdateRoleCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("Role not found.");
    }

    [Fact]
    public async Task Handle_WhenPermissionsProvided_UpdatesRoleAndPermissions()
    {
        using var identity = TestIdentityFactory.Create();
        var tenantId = Guid.NewGuid();
        await SeedTenantWithPermissionsAsync(identity.Context, tenantId);

        var role = new ApplicationRole { Id = Guid.NewGuid(), Name = "Role", TenantId = tenantId };
        (await identity.RoleManager.CreateAsync(role)).Succeeded.Should().BeTrue();

        var permission = await identity.Context.Permissions.FirstAsync(TestContext.Current.CancellationToken);

        var request = new UpdateRoleRequest
        {
            Id = role.Id,
            Name = "Updated",
            PermissionIds = [permission.Id]
        };

        var handler = new UpdateRoleCommandWithRollbackHandler(
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new RoleMapper(),
            NullLogger<UpdateRoleCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new UpdateRoleCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        identity.Context.ChangeTracker.Clear();
        var updated = await identity.Context.Roles.Include(r => r.Permissions).SingleAsync(r => r.Id == role.Id, TestContext.Current.CancellationToken);
        updated.Name.Should().Be("Updated");
        updated.Permissions.Should().ContainSingle(p => p.Id == permission.Id);
    }

    [Fact]
    public async Task Handle_WhenPermissionsMissing_ReturnsFailure()
    {
        using var identity = TestIdentityFactory.Create();
        var tenantId = Guid.NewGuid();
        await SeedTenantWithPermissionsAsync(identity.Context, tenantId);

        var role = new ApplicationRole { Id = Guid.NewGuid(), Name = "Role", TenantId = tenantId };
        (await identity.RoleManager.CreateAsync(role)).Succeeded.Should().BeTrue();

        var request = new UpdateRoleRequest
        {
            Id = role.Id,
            Name = "Updated",
            PermissionIds = [Guid.NewGuid()]
        };

        var handler = new UpdateRoleCommandWithRollbackHandler(
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new RoleMapper(),
            NullLogger<UpdateRoleCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new UpdateRoleCommandWithRollback(request), TestContext.Current.CancellationToken);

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

        var role = new ApplicationRole { Id = Guid.NewGuid(), Name = "Role", TenantId = tenantId };
        (await identity.RoleManager.CreateAsync(role)).Succeeded.Should().BeTrue();

        var request = new UpdateRoleRequest { Id = role.Id, Name = string.Empty, PermissionIds = [] };

        var handler = new UpdateRoleCommandWithRollbackHandler(
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new RoleMapper(),
            NullLogger<UpdateRoleCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new UpdateRoleCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Handle_WhenNoPermissionsProvided_ClearsExistingPermissions()
    {
        using var identity = TestIdentityFactory.Create();
        var tenantId = Guid.NewGuid();
        await SeedTenantWithPermissionsAsync(identity.Context, tenantId);

        var role = new ApplicationRole { Id = Guid.NewGuid(), Name = "Role", TenantId = tenantId };
        (await identity.RoleManager.CreateAsync(role)).Succeeded.Should().BeTrue();

        var permission = await identity.Context.Permissions.FirstAsync(TestContext.Current.CancellationToken);
        var trackedRole = await identity.Context.Roles.Include(r => r.Permissions).SingleAsync(r => r.Id == role.Id, TestContext.Current.CancellationToken);
        trackedRole.Permissions.Add(permission);
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = new UpdateRoleRequest
        {
            Id = role.Id,
            Name = "Updated",
            PermissionIds = []
        };

        var handler = new UpdateRoleCommandWithRollbackHandler(
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new RoleMapper(),
            NullLogger<UpdateRoleCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(new UpdateRoleCommandWithRollback(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        identity.Context.ChangeTracker.Clear();
        var updated = await identity.Context.Roles.Include(r => r.Permissions).SingleAsync(r => r.Id == role.Id, TestContext.Current.CancellationToken);
        updated.Permissions.Should().BeEmpty();
    }

    [Fact]
    public async Task ExecuteCommand_RegistersRollbackActions_AllowsManualRollback()
    {
        using var identity = TestIdentityFactory.Create();
        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var role = new ApplicationRole { Id = Guid.NewGuid(), Name = "Role", TenantId = tenantId };
        (await identity.RoleManager.CreateAsync(role)).Succeeded.Should().BeTrue();

        var request = new UpdateRoleRequest { Id = role.Id, Name = "Updated", PermissionIds = [] };

        var handler = new TestableUpdateRoleCommandWithRollbackHandler(
            identity.RoleManager,
            identity.Context,
            new TestTenantService(tenantId),
            new RoleMapper(),
            NullLogger<UpdateRoleCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        using var rollbackContext = new RollbackContext(NullLogger<RollbackContext>.Instance);
        var response = await handler.ExecuteAsync(new UpdateRoleCommandWithRollback(request), rollbackContext, TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();

        await rollbackContext.ExecuteRollbackAsync(TestContext.Current.CancellationToken);

        var reloaded = await identity.RoleManager.FindByIdAsync(role.Id.ToString());
        reloaded!.Name.Should().Be("Role");
    }

    private static async Task SeedTenantWithPermissionsAsync(ApplicationDbContext context, Guid tenantId)
    {
        context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
        var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
        var service = new Service { Id = Guid.NewGuid(), Title = "Service", ApplicationId = app.Id };
        var permission = new Permission
        {
            Id = Guid.NewGuid(),
            Name = "Read",
            Value = "read",
            ApiEndpoint = "/read",
            HttpVerb = HttpVerbs.Get,
            ServiceId = service.Id
        };
        context.Applications.Add(app);
        context.Services.Add(service);
        context.Permissions.Add(permission);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    private sealed class TestTenantService(Guid tenantId) : ITenantService
    {
        public Guid TenantId => tenantId;
    }

    private sealed class TestableUpdateRoleCommandWithRollbackHandler(
        RoleManager<ApplicationRole> roleManager,
        ApplicationDbContext context,
        ITenantService tenantService,
        RoleMapper roleMapper,
        ILogger<UpdateRoleCommandWithRollbackHandler> logger,
        ILoggerFactory loggerFactory)
        : UpdateRoleCommandWithRollbackHandler(roleManager, context, tenantService, roleMapper, logger, loggerFactory)
    {
        public Task<Response<RoleDto>> ExecuteAsync(UpdateRoleCommandWithRollback request, RollbackContext rollbackContext, CancellationToken cancellationToken)
        {
            return base.ExecuteCommandAsync(request, rollbackContext, cancellationToken);
        }
    }
}
