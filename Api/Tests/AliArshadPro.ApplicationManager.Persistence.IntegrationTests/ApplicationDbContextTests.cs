using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Testing;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ApplicationEntity = AliArshadPro.ApplicationManager.Domain.Entities.Application;

namespace AliArshadPro.ApplicationManager.Persistence.IntegrationTests;

public class ApplicationDbContextTests
{
    [Fact]
    public async Task SaveChangesAsync_AddEntity_SetsCreatedBy()
    {
        using var database = new SqliteInMemoryDatabase();
        var userId = Guid.NewGuid();
        await using var context = TestDbContextFactory.Create(database.Connection, userId);

        var entity = new ApplicationEntity { Title = "Test App", CreatedDate = default };

        context.Applications.Add(entity);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        entity.CreatedBy.Should().Be(userId);
        entity.CreatedDate.Should().NotBe(default);
    }

    [Fact]
    public async Task SaveChangesAsync_ModifiedEntity_SetsModificationAudit()
    {
        using var database = new SqliteInMemoryDatabase();
        var userId = Guid.NewGuid();
        await using var context = TestDbContextFactory.Create(database.Connection, userId);

        var entity = new ApplicationEntity { Title = "Before" };
        context.Applications.Add(entity);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        entity.Title = "After";
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        entity.ModifiedBy.Should().Be(userId);
        entity.ModifiedDate.Should().NotBeNull();
    }

    [Fact]
    public async Task RemoveEntity_SoftDeletesAndIsFiltered()
    {
        using var database = new SqliteInMemoryDatabase();
        var userId = Guid.NewGuid();
        await using var context = TestDbContextFactory.Create(database.Connection, userId);

        var entity = new ApplicationEntity { Title = "Soft Delete" };
        context.Applications.Add(entity);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        context.Applications.Remove(entity);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.ChangeTracker.Clear();

        var visible = await context.Applications.SingleOrDefaultAsync(a => a.Id == entity.Id, TestContext.Current.CancellationToken);
        visible.Should().BeNull();

        var deleted = await context.Applications.IgnoreQueryFilters()
            .SingleOrDefaultAsync(a => a.Id == entity.Id, TestContext.Current.CancellationToken);

        deleted.Should().NotBeNull();
        deleted!.IsDeleted.Should().BeTrue();
        deleted.ModifiedBy.Should().Be(userId);
        deleted.ModifiedDate.Should().NotBeNull();
    }

    [Fact]
    public async Task QueryFilter_HidesEntitiesMarkedDeleted()
    {
        using var database = new SqliteInMemoryDatabase();
        await using var context = TestDbContextFactory.Create(database.Connection);

        var entity = new ApplicationEntity { Title = "Hidden", IsDeleted = true };
        context.Applications.Add(entity);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.ChangeTracker.Clear();

        var visible = await context.Applications.ToListAsync(TestContext.Current.CancellationToken);
        visible.Should().BeEmpty();

        var all = await context.Applications.IgnoreQueryFilters().ToListAsync(TestContext.Current.CancellationToken);
        all.Should().HaveCount(1);
    }

    [Fact]
    public async Task SaveChangesAsync_DuplicateApplicationTitle_Throws()
    {
        using var database = new SqliteInMemoryDatabase();
        await using var context = TestDbContextFactory.Create(database.Connection);

        context.Applications.Add(new ApplicationEntity { Title = "Unique" });
        context.Applications.Add(new ApplicationEntity { Title = "Unique" });

        var act = async () => await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<DbUpdateException>();
    }

    [Fact]
    public async Task CascadeDelete_Tenant_RemovesTenantSubscriptions()
    {
        using var database = new SqliteInMemoryDatabase();
        await using var context = TestDbContextFactory.Create(database.Connection);

        var tenantId = Guid.NewGuid();
        var planId = Guid.NewGuid();
        var subscriptionId = Guid.NewGuid();

        context.Tenants.Add(new Tenant
        {
            Id = tenantId,
            OrganizationName = "Tenant",
            Url = "https://tenant.local"
        });

        context.SubscriptionPlans.Add(new SubscriptionPlan
        {
            Id = planId,
            Title = "Plan"
        });

        context.TenantSubscriptions.Add(new TenantSubscription
        {
            Id = subscriptionId,
            TenantId = tenantId,
            SubscriptionPlanId = planId,
            StartsAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        await context.Database.ExecuteSqlRawAsync(
            "DELETE FROM \"Tenants\" WHERE \"Id\" = {0}", tenantId);

        var remaining = await context.TenantSubscriptions
            .IgnoreQueryFilters()
            .CountAsync(ts => ts.Id == subscriptionId, TestContext.Current.CancellationToken);

        remaining.Should().Be(0);
    }

    [Fact]
    public async Task CascadeDelete_Application_RemovesServicesAndPermissions()
    {
        using var database = new SqliteInMemoryDatabase();
        await using var context = TestDbContextFactory.Create(database.Connection);

        var appId = Guid.NewGuid();
        var serviceId = Guid.NewGuid();
        var permissionId = Guid.NewGuid();

        context.Applications.Add(new ApplicationEntity
        {
            Id = appId,
            Title = "Cascade App"
        });

        context.Services.Add(new Service
        {
            Id = serviceId,
            ApplicationId = appId,
            Title = "Cascade Service"
        });

        context.Permissions.Add(new Permission
        {
            Id = permissionId,
            Name = "Read",
            Value = "permissions.read",
            ApiEndpoint = "/permissions",
            HttpVerb = HttpVerbs.Get,
            ServiceId = serviceId
        });

        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        await context.Database.ExecuteSqlRawAsync(
            "DELETE FROM \"Applications\" WHERE \"Id\" = {0}", appId);

        var remainingServices = await context.Services
            .IgnoreQueryFilters()
            .CountAsync(s => s.Id == serviceId, TestContext.Current.CancellationToken);
        var remainingPermissions = await context.Permissions
            .IgnoreQueryFilters()
            .CountAsync(p => p.Id == permissionId, TestContext.Current.CancellationToken);

        remainingServices.Should().Be(0);
        remainingPermissions.Should().Be(0);
    }

    [Fact]
    public async Task Migrations_CreateScript_ContainsCoreTables()
    {
        using var database = new SqliteInMemoryDatabase();
        await using var context = TestDbContextFactory.Create(database.Connection);

        var script = context.Database.GenerateCreateScript();

        script.Should().Contain("CREATE TABLE \"Applications\"");
        script.Should().Contain("CREATE TABLE \"Tenants\"");
        script.Should().Contain("CREATE TABLE \"SubscriptionPlans\"");
    }
}
