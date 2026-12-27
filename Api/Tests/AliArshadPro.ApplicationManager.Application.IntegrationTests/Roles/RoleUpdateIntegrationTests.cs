using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Roles.Commands;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Testing;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliArshadPro.ApplicationManager.Application.IntegrationTests.Roles;

public class RoleUpdateIntegrationTests
{
    [Fact]
    public async Task UpdateRole_ChangesName()
    {
        using var database = new SqliteInMemoryDatabase();
        var currentUserId = Guid.NewGuid();
        using var identityContext = IdentityTestFactory.Create(database.Connection, currentUserId);
        var context = identityContext.Context;

        var tenant = new Tenant { OrganizationName = "Acme", Url = "https://acme.example" };
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var role = new ApplicationRole { Name = "Managers", TenantId = tenant.Id };
        var createResult = await identityContext.RoleManager.CreateAsync(role);
        createResult.Succeeded.Should().BeTrue();

        var handler = new UpdateRoleCommandWithRollbackHandler(
            identityContext.RoleManager,
            context,
            new TestTenantService(tenant.Id),
            new RoleMapper(),
            NullLogger<UpdateRoleCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(
            new UpdateRoleCommandWithRollback(new UpdateRoleRequest
            {
                Id = role.Id,
                Name = "Updated Managers",
                TenantId = tenant.Id,
                PermissionIds = []
            }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();

        var updatedRole = await context.Roles
            .Include(r => r.Permissions)
            .SingleAsync(r => r.Id == role.Id, TestContext.Current.CancellationToken);

        updatedRole.Name.Should().Be("Updated Managers");
        updatedRole.Permissions.Should().BeEmpty();
    }

    [Fact]
    public async Task UpdateRole_WithMissingPermissionId_ReturnsFailure()
    {
        using var database = new SqliteInMemoryDatabase();
        var currentUserId = Guid.NewGuid();
        using var identityContext = IdentityTestFactory.Create(database.Connection, currentUserId);
        var context = identityContext.Context;

        var tenant = new Tenant { OrganizationName = "Acme", Url = "https://acme.example" };
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var role = new ApplicationRole { Name = "Managers", TenantId = tenant.Id };
        var createResult = await identityContext.RoleManager.CreateAsync(role);
        createResult.Succeeded.Should().BeTrue();

        var missingPermissionId = Guid.NewGuid();

        var handler = new UpdateRoleCommandWithRollbackHandler(
            identityContext.RoleManager,
            context,
            new TestTenantService(tenant.Id),
            new RoleMapper(),
            NullLogger<UpdateRoleCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var response = await handler.Handle(
            new UpdateRoleCommandWithRollback(new UpdateRoleRequest
            {
                Id = role.Id,
                Name = "Updated Managers",
                TenantId = tenant.Id,
                PermissionIds = [missingPermissionId]
            }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().StartWith("Some permissions not found");
    }

    private sealed class TestTenantService(Guid tenantId) : ITenantService
    {
        public Guid TenantId { get; } = tenantId;
    }
}
