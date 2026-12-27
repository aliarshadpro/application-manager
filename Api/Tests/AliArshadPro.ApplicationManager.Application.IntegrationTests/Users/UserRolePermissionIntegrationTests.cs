using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Roles.Commands;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Application.Users.Commands;
using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Common.Interfaces.Authentication;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Identity;
using AliArshadPro.ApplicationManager.Testing;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using ApplicationEntity = AliArshadPro.ApplicationManager.Domain.Entities.Application;

namespace AliArshadPro.ApplicationManager.Application.IntegrationTests.Users;

public class UserRolePermissionIntegrationTests
{
    [Fact]
    public async Task CreateUser_WithRole_AssignsRoleAndResolvesPermissions()
    {
        using var database = new SqliteInMemoryDatabase();
        var currentUserId = Guid.NewGuid();
        using var identityContext = IdentityTestFactory.Create(database.Connection, currentUserId);
        var context = identityContext.Context;

        var tenant = new Tenant { OrganizationName = "Acme", Url = "https://acme.example" };
        var application = new ApplicationEntity { Title = "Core" };
        var service = new Service { Title = "Users", Application = application };
        var permission = new Permission
        {
            Name = "Read Users",
            Service = service,
            Value = "permissions.users.read",
            ApiEndpoint = "/users",
            HttpVerb = HttpVerbs.Get
        };

        context.Tenants.Add(tenant);
        context.Applications.Add(application);
        context.Services.Add(service);
        context.Permissions.Add(permission);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var roleHandler = new CreateRoleCommandWithRollbackHandler(
            identityContext.RoleManager,
            context,
            new TestTenantService(tenant.Id),
            new RoleMapper(),
            NullLogger<CreateRoleCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var roleResponse = await roleHandler.Handle(
            new CreateRoleCommandWithRollback(new CreateRoleRequest
            {
                Name = "Managers",
                TenantId = tenant.Id,
                PermissionIds = [permission.Id]
            }),
            TestContext.Current.CancellationToken);

        roleResponse.IsSuccess.Should().BeTrue();

        var role = await context.Roles.SingleAsync(r => r.Name == "Managers", TestContext.Current.CancellationToken);

        var createUserHandler = new CreateUserCommandWithRollbackHandler(
            identityContext.UserManager,
            identityContext.RoleManager,
            context,
            new TestTenantService(tenant.Id),
            new UserMapper(),
            NullLogger<CreateUserCommandWithRollbackHandler>.Instance,
            NullLoggerFactory.Instance);

        var userResponse = await createUserHandler.Handle(
            new CreateUserCommandWithRollback(new CreateUserRequest
            {
                Email = "manager@example.com",
                UserName = "manager",
                Password = "password",
                DisplayName = "AliArshadPro.ApplicationManager",
                RolesId = [role.Id]
            }),
            TestContext.Current.CancellationToken);

        userResponse.IsSuccess.Should().BeTrue();
        userResponse.Result.Roles.Should().ContainSingle(r => r.Name == "Managers");

        var loggedInUserService = new LoggedInUserService(
            new Microsoft.AspNetCore.Http.HttpContextAccessor(),
            identityContext.UserManager,
            identityContext.RoleManager,
            new TestCurrentUserService(userResponse.Result.Id),
            context);

        var permissionNames = await loggedInUserService.GetCurrentUserPermissionNamesAsync();
        permissionNames.Should().Contain("Read Users");
    }

    private sealed class TestTenantService(Guid tenantId) : ITenantService
    {
        public Guid TenantId { get; } = tenantId;
    }

    private sealed class TestCurrentUserService(Guid userId) : ICurrentUserService
    {
        public Guid UserId { get; } = userId;
        public bool IsAuthenticated => true;
    }
}
