using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Common.Interfaces.Authentication;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using ApplicationEntity = AliArshadPro.ApplicationManager.Domain.Entities.Application;

namespace AliArshadPro.ApplicationManager.Identity.UnitTests.Services;

public class LoggedInUserServiceTests
{
    [Fact]
    public async Task GetCurrentUserAsync_ReturnsUserWithTenantAndSubscription()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var planId = Guid.NewGuid();
        var subscriptionId = Guid.NewGuid();

        using var identity = CreateIdentityContext(userId);
        identity.Context.Tenants.Add(new Tenant
        {
            Id = tenantId,
            OrganizationName = "Tenant",
            Url = "https://tenant.local"
        });
        identity.Context.SubscriptionPlans.Add(new SubscriptionPlan
        {
            Id = planId,
            Title = "Plan"
        });
        identity.Context.TenantSubscriptions.Add(new TenantSubscription
        {
            Id = subscriptionId,
            TenantId = tenantId,
            SubscriptionPlanId = planId,
            StartsAt = DateTime.UtcNow
        });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var user = new ApplicationUser
        {
            Id = userId,
            UserName = "user",
            Email = "user@example.com",
            DisplayName = "User",
            TenantId = tenantId,
            TenantSubscriptionId = subscriptionId
        };

        var createResult = await identity.UserManager.CreateAsync(user, "Passw0rd!");
        createResult.Succeeded.Should().BeTrue();

        var service = CreateService(identity);

        var result = await service.GetCurrentUserAsync();

        result.Id.Should().Be(userId);
        result.Tenant.Id.Should().Be(tenantId);
        result.TenantSubscription.Should().NotBeNull();
        result.TenantSubscription!.SubscriptionPlan.Should().NotBeNull();
        result.TenantSubscription.SubscriptionPlan!.Id.Should().Be(planId);
    }

    [Fact]
    public async Task GetCurrentUserAsync_WhenSubscriptionMissing_ReturnsNullSubscription()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();

        using var identity = CreateIdentityContext(userId);
        identity.Context.Tenants.Add(new Tenant
        {
            Id = tenantId,
            OrganizationName = "Tenant",
            Url = "https://tenant.local"
        });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var user = new ApplicationUser
        {
            Id = userId,
            UserName = "user",
            Email = "user@example.com",
            DisplayName = "User",
            TenantId = tenantId
        };

        (await identity.UserManager.CreateAsync(user, "Passw0rd!")).Succeeded.Should().BeTrue();

        var service = CreateService(identity);

        var result = await service.GetCurrentUserAsync();

        result.Tenant.Should().NotBeNull();
        result.Tenant.Id.Should().Be(tenantId);
        result.TenantSubscription.Should().BeNull();
    }

    [Fact]
    public async Task GetCurrentUserAsync_WhenUserMissing_Throws()
    {
        var userId = Guid.NewGuid();

        using var identity = CreateIdentityContext(userId);
        var service = CreateService(identity);

        var act = async () => await service.GetCurrentUserAsync();

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task GetCurrentUserRolesAsync_ReturnsAssignedRoles()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();

        using var identity = CreateIdentityContext(userId);
        identity.Context.Tenants.Add(new Tenant
        {
            Id = tenantId,
            OrganizationName = "Tenant",
            Url = "https://tenant.local"
        });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var user = new ApplicationUser
        {
            Id = userId,
            UserName = "user",
            Email = "user@example.com",
            DisplayName = "User",
            TenantId = tenantId
        };
        var role = new ApplicationRole
        {
            Name = "AliArshadPro.ApplicationManager",
            NormalizedName = "MANAGER",
            TenantId = tenantId,
            ConcurrencyStamp = Guid.NewGuid().ToString()
        };

        (await identity.UserManager.CreateAsync(user, "Passw0rd!")).Succeeded.Should().BeTrue();
        (await identity.RoleManager.CreateAsync(role)).Succeeded.Should().BeTrue();
        (await identity.UserManager.AddToRoleAsync(user, role.Name!)).Succeeded.Should().BeTrue();

        var service = CreateService(identity);

        var roles = await service.GetCurrentUserRolesAsync();

        roles.Should().Contain(r => r.Name == "AliArshadPro.ApplicationManager");
    }

    [Fact]
    public async Task GetCurrentUserPermissionValuesAsync_ReturnsDirectAndRolePermissions()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();

        using var identity = CreateIdentityContext(userId);
        identity.Context.Tenants.Add(new Tenant
        {
            Id = tenantId,
            OrganizationName = "Tenant",
            Url = "https://tenant.local"
        });

        var application = new ApplicationEntity { Id = Guid.NewGuid(), Title = "App" };
        var serviceEntity = new Service
        {
            Id = Guid.NewGuid(),
            Title = "Service",
            ApplicationId = application.Id
        };

        var directPermission = new Permission
        {
            Id = Guid.NewGuid(),
            Name = "Direct",
            Value = "permissions.direct",
            ApiEndpoint = "/direct",
            HttpVerb = HttpVerbs.Get,
            ServiceId = serviceEntity.Id
        };
        var rolePermission = new Permission
        {
            Id = Guid.NewGuid(),
            Name = "Role",
            Value = "permissions.role",
            ApiEndpoint = "/role",
            HttpVerb = HttpVerbs.Get,
            ServiceId = serviceEntity.Id
        };

        identity.Context.Applications.Add(application);
        identity.Context.Services.Add(serviceEntity);
        identity.Context.Permissions.AddRange(directPermission, rolePermission);

        var user = new ApplicationUser
        {
            Id = userId,
            UserName = "user",
            Email = "user@example.com",
            DisplayName = "User",
            TenantId = tenantId,
            Permissions = new List<Permission> { directPermission }
        };
        var role = new ApplicationRole
        {
            Name = "AliArshadPro.ApplicationManager",
            NormalizedName = "MANAGER",
            TenantId = tenantId,
            ConcurrencyStamp = Guid.NewGuid().ToString(),
            Permissions = new List<Permission> { rolePermission }
        };

        (await identity.UserManager.CreateAsync(user, "Passw0rd!")).Succeeded.Should().BeTrue();
        (await identity.RoleManager.CreateAsync(role)).Succeeded.Should().BeTrue();
        (await identity.UserManager.AddToRoleAsync(user, role.Name!)).Succeeded.Should().BeTrue();
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var service = CreateService(identity);

        var permissions = await service.GetCurrentUserPermissionValuesAsync();

        permissions.Should().Contain("permissions.direct");
        permissions.Should().Contain("permissions.role");
    }

    [Fact]
    public async Task GetCurrentUserPermissionValuesAsync_WhenNoPermissions_ReturnsEmpty()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();

        using var identity = CreateIdentityContext(userId);
        identity.Context.Tenants.Add(new Tenant
        {
            Id = tenantId,
            OrganizationName = "Tenant",
            Url = "https://tenant.local"
        });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var user = new ApplicationUser
        {
            Id = userId,
            UserName = "user",
            Email = "user@example.com",
            DisplayName = "User",
            TenantId = tenantId
        };

        (await identity.UserManager.CreateAsync(user, "Passw0rd!")).Succeeded.Should().BeTrue();

        var service = CreateService(identity);

        var permissions = await service.GetCurrentUserPermissionValuesAsync();

        permissions.Should().BeEmpty();
    }

    [Fact]
    public async Task GetCurrentUserPermissionNamesAsync_ReturnsNames()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();

        using var identity = CreateIdentityContext(userId);
        identity.Context.Tenants.Add(new Tenant
        {
            Id = tenantId,
            OrganizationName = "Tenant",
            Url = "https://tenant.local"
        });

        var application = new ApplicationEntity { Id = Guid.NewGuid(), Title = "App" };
        var serviceEntity = new Service
        {
            Id = Guid.NewGuid(),
            Title = "Service",
            ApplicationId = application.Id
        };

        var permission = new Permission
        {
            Id = Guid.NewGuid(),
            Name = "Direct",
            Value = "permissions.direct",
            ApiEndpoint = "/direct",
            HttpVerb = HttpVerbs.Get,
            ServiceId = serviceEntity.Id
        };

        identity.Context.Applications.Add(application);
        identity.Context.Services.Add(serviceEntity);
        identity.Context.Permissions.Add(permission);

        var user = new ApplicationUser
        {
            Id = userId,
            UserName = "user",
            Email = "user@example.com",
            DisplayName = "User",
            TenantId = tenantId,
            Permissions = new List<Permission> { permission }
        };

        (await identity.UserManager.CreateAsync(user, "Passw0rd!")).Succeeded.Should().BeTrue();
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var service = CreateService(identity);

        var names = await service.GetCurrentUserPermissionNamesAsync();

        names.Should().Contain("Direct");
    }

    [Fact]
    public async Task GetCurrentUserSubscriptionAsync_ReturnsNullWhenNoSubscription()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();

        using var identity = CreateIdentityContext(userId);
        identity.Context.Tenants.Add(new Tenant
        {
            Id = tenantId,
            OrganizationName = "Tenant",
            Url = "https://tenant.local"
        });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var user = new ApplicationUser
        {
            Id = userId,
            UserName = "user",
            Email = "user@example.com",
            DisplayName = "User",
            TenantId = tenantId
        };

        (await identity.UserManager.CreateAsync(user, "Passw0rd!")).Succeeded.Should().BeTrue();

        var service = CreateService(identity);

        var subscription = await service.GetCurrentUserSubscriptionAsync();

        subscription.Should().BeNull();
    }

    [Fact]
    public async Task GetCurrentUserSubscriptionAsync_ReturnsPlanWhenExists()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var planId = Guid.NewGuid();
        var subscriptionId = Guid.NewGuid();

        using var identity = CreateIdentityContext(userId);
        identity.Context.Tenants.Add(new Tenant
        {
            Id = tenantId,
            OrganizationName = "Tenant",
            Url = "https://tenant.local"
        });
        identity.Context.SubscriptionPlans.Add(new SubscriptionPlan
        {
            Id = planId,
            Title = "Plan"
        });
        identity.Context.TenantSubscriptions.Add(new TenantSubscription
        {
            Id = subscriptionId,
            TenantId = tenantId,
            SubscriptionPlanId = planId,
            StartsAt = DateTime.UtcNow
        });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var user = new ApplicationUser
        {
            Id = userId,
            UserName = "user",
            Email = "user@example.com",
            DisplayName = "User",
            TenantId = tenantId,
            TenantSubscriptionId = subscriptionId
        };

        (await identity.UserManager.CreateAsync(user, "Passw0rd!")).Succeeded.Should().BeTrue();

        var service = CreateService(identity);

        var subscriptionPlan = await service.GetCurrentUserSubscriptionAsync();

        subscriptionPlan.Should().NotBeNull();
        subscriptionPlan!.Id.Should().Be(planId);
    }

    [Fact]
    public async Task GetCurrentUserTenantAsync_ThrowsWhenMissingTenant()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();

        using var identity = CreateIdentityContext(userId);

        identity.Context.Tenants.Add(new Tenant
        {
            Id = tenantId,
            OrganizationName = "Tenant",
            Url = "https://tenant.local",
            IsDeleted = true
        });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var user = new ApplicationUser
        {
            Id = userId,
            UserName = "user",
            Email = "user@example.com",
            DisplayName = "User",
            TenantId = tenantId
        };

        (await identity.UserManager.CreateAsync(user, "Passw0rd!")).Succeeded.Should().BeTrue();

        var service = CreateService(identity);

        var act = async () => await service.GetCurrentUserTenantAsync();

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task GetCurrentUserRolesAsync_WhenNotAuthenticated_Throws()
    {
        var userId = Guid.NewGuid();
        using var identity = CreateIdentityContext(userId);

        var service = CreateService(identity, new TestCurrentUserService(userId, isAuthenticated: false));

        var act = async () => await service.GetCurrentUserRolesAsync();

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    private static LoggedInUserService CreateService(IdentityTestContext identity, ICurrentUserService? currentUserService = null)
    {
        var httpContextAccessor = new Mock<IHttpContextAccessor>();
        httpContextAccessor.SetupGet(a => a.HttpContext).Returns(new DefaultHttpContext());

        return new LoggedInUserService(
            httpContextAccessor.Object,
            identity.UserManager,
            identity.RoleManager,
            currentUserService ?? identity.Provider.GetRequiredService<ICurrentUserService>(),
            identity.Context);
    }

    private static IdentityTestContext CreateIdentityContext(Guid currentUserId)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<ICurrentUserService>(new TestCurrentUserService(currentUserId));

        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(connection).EnableSensitiveDataLogging());

        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
            })
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();

        return new IdentityTestContext(provider, context, connection,
            provider.GetRequiredService<UserManager<ApplicationUser>>(),
            provider.GetRequiredService<RoleManager<ApplicationRole>>());
    }

    private sealed record IdentityTestContext(
        ServiceProvider Provider,
        ApplicationDbContext Context,
        SqliteConnection Connection,
        UserManager<ApplicationUser> UserManager,
        RoleManager<ApplicationRole> RoleManager) : IDisposable
    {
        public void Dispose()
        {
            Context.Dispose();
            Provider.Dispose();
            Connection.Dispose();
        }
    }

    private sealed class TestCurrentUserService(Guid userId, bool isAuthenticated = true) : ICurrentUserService
    {
        public Guid UserId { get; } = userId;
        public bool IsAuthenticated => isAuthenticated;
    }
}
