using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Commands;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Testing;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Application.IntegrationTests.TenantSubscriptions;

public class TenantSubscriptionFlowIntegrationTests
{
    [Fact]
    public async Task CreateTenantSubscription_ReturnsDtoWithRemainingSeats()
    {
        using var database = new SqliteInMemoryDatabase();
        await using var context = TestDbContextFactory.Create(database.Connection);

        var tenant = new Tenant { OrganizationName = "Acme", Url = "https://acme.example" };
        var plan = new SubscriptionPlan { Title = "Basic" };
        context.Tenants.Add(tenant);
        context.SubscriptionPlans.Add(plan);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new CreateTenantSubscriptionCommandHandler(
            context,
            new TestTenantService(tenant.Id),
            new TenantSubscriptionMapper(),
            new Mappings.SubscriptionPlanMapper());

        var response = await handler.Handle(
            new CreateTenantSubscriptionCommand(new CreateTenantSubscriptionRequest
            {
                SubscriptionPlanId = plan.Id,
                MaxSeats = 5
            }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.TenantId.Should().Be(tenant.Id);
        response.Result.SubscriptionPlanId.Should().Be(plan.Id);
        response.Result.AssignedSeats.Should().Be(0);
        response.Result.RemainingSeats.Should().Be(5);
    }

    [Fact]
    public async Task UpdateTenantSubscription_FailsWhenMaxSeatsBelowAssignments()
    {
        using var database = new SqliteInMemoryDatabase();
        await using var context = TestDbContextFactory.Create(database.Connection);

        var tenant = new Tenant { OrganizationName = "Acme", Url = "https://acme.example" };
        var plan = new SubscriptionPlan { Title = "Pro" };
        context.Tenants.Add(tenant);
        context.SubscriptionPlans.Add(plan);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var subscription = new TenantSubscription
        {
            TenantId = tenant.Id,
            SubscriptionPlanId = plan.Id,
            MaxSeats = 2
        };
        context.TenantSubscriptions.Add(subscription);

        var user = new ApplicationUser
        {
            TenantId = tenant.Id,
            TenantSubscriptionId = subscription.Id,
            DisplayName = "User One",
            UserName = "user1"
        };
        var userTwo = new ApplicationUser
        {
            TenantId = tenant.Id,
            TenantSubscriptionId = subscription.Id,
            DisplayName = "User Two",
            UserName = "user2"
        };
        context.Users.Add(user);
        context.Users.Add(userTwo);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new UpdateTenantSubscriptionCommandHandler(
            context,
            new TestTenantService(tenant.Id),
            new TenantSubscriptionMapper(),
            new Mappings.SubscriptionPlanMapper());

        var response = await handler.Handle(
            new UpdateTenantSubscriptionCommand(new UpdateTenantSubscriptionRequest
            {
                Id = subscription.Id,
                MaxSeats = 1
            }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("Max seats cannot be lower than current assignments.");
    }

    [Fact]
    public async Task DeleteTenantSubscription_FailsWhenUsersAssigned()
    {
        using var database = new SqliteInMemoryDatabase();
        await using var context = TestDbContextFactory.Create(database.Connection);

        var tenant = new Tenant { OrganizationName = "Acme", Url = "https://acme.example" };
        var plan = new SubscriptionPlan { Title = "Pro" };
        context.Tenants.Add(tenant);
        context.SubscriptionPlans.Add(plan);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var subscription = new TenantSubscription
        {
            TenantId = tenant.Id,
            SubscriptionPlanId = plan.Id
        };
        context.TenantSubscriptions.Add(subscription);
        context.Users.Add(new ApplicationUser
        {
            TenantId = tenant.Id,
            TenantSubscriptionId = subscription.Id,
            DisplayName = "User One",
            UserName = "user1"
        });
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new DeleteTenantSubscriptionCommandHandler(context, new TestTenantService(tenant.Id));
        var response = await handler.Handle(new DeleteTenantSubscriptionCommand(subscription.Id), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("Cannot delete tenant subscription that is assigned to users.");
    }

    [Fact]
    public async Task DeleteTenantSubscription_WhenNoUsers_DeletesEntity()
    {
        using var database = new SqliteInMemoryDatabase();
        await using var context = TestDbContextFactory.Create(database.Connection);

        var tenant = new Tenant { OrganizationName = "Acme", Url = "https://acme.example" };
        var plan = new SubscriptionPlan { Title = "Pro" };
        context.Tenants.Add(tenant);
        context.SubscriptionPlans.Add(plan);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var subscription = new TenantSubscription
        {
            TenantId = tenant.Id,
            SubscriptionPlanId = plan.Id
        };
        context.TenantSubscriptions.Add(subscription);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new DeleteTenantSubscriptionCommandHandler(context, new TestTenantService(tenant.Id));
        var response = await handler.Handle(new DeleteTenantSubscriptionCommand(subscription.Id), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();

        var visible = await context.TenantSubscriptions.SingleOrDefaultAsync(ts => ts.Id == subscription.Id, TestContext.Current.CancellationToken);
        visible.Should().BeNull();
    }

    private sealed class TestTenantService(Guid tenantId) : ITenantService
    {
        public Guid TenantId { get; } = tenantId;
    }
}
