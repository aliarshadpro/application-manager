using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Commands;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Testing;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ApplicationEntity = AliArshadPro.ApplicationManager.Domain.Entities.Application;

namespace AliArshadPro.ApplicationManager.Application.IntegrationTests.SubscriptionPlans;

public class SubscriptionPlanIntegrationTests
{
    [Fact]
    public async Task CreateSubscriptionPlan_WithServices_AssignsServices()
    {
        using var database = new SqliteInMemoryDatabase();
        await using var context = TestDbContextFactory.Create(database.Connection);

        var application = new ApplicationEntity { Title = "Core" };
        var service = new Service { Title = "Users", Application = application };
        context.Applications.Add(application);
        context.Services.Add(service);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new CreateSubscriptionPlanCommandHandler(context, new Mappings.SubscriptionPlanMapper());
        var response = await handler.Handle(
            new CreateSubscriptionPlanCommand(new CreateSubscriptionPlanRequest
            {
                Title = "Starter",
                ServiceIds = [service.Id]
            }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.Title.Should().Be("Starter");

        var createdPlan = await context.SubscriptionPlans
            .Include(sp => sp.Services)
            .SingleAsync(sp => sp.Id == response.Result.Id, TestContext.Current.CancellationToken);

        createdPlan.Services.Should().ContainSingle(s => s.Id == service.Id);
    }

    [Fact]
    public async Task UpdateSubscriptionPlan_UpdatesServices()
    {
        using var database = new SqliteInMemoryDatabase();
        await using var context = TestDbContextFactory.Create(database.Connection);

        var application = new ApplicationEntity { Title = "Core" };
        var serviceA = new Service { Title = "Users", Application = application };
        var serviceB = new Service { Title = "Billing", Application = application };
        context.Applications.Add(application);
        context.Services.AddRange(serviceA, serviceB);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var plan = new SubscriptionPlan { Title = "Starter" };
        plan.Services.Add(serviceA);
        context.SubscriptionPlans.Add(plan);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new UpdateSubscriptionPlanCommandHandler(context, new Mappings.SubscriptionPlanMapper());
        var response = await handler.Handle(
            new UpdateSubscriptionPlanCommand(new UpdateSubscriptionPlanRequest
            {
                Id = plan.Id,
                Title = "Pro",
                ServiceIds = [serviceB.Id]
            }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.Title.Should().Be("Pro");

        var updatedPlan = await context.SubscriptionPlans
            .Include(sp => sp.Services)
            .SingleAsync(sp => sp.Id == plan.Id, TestContext.Current.CancellationToken);

        updatedPlan.Services.Should().ContainSingle(s => s.Id == serviceB.Id);
        updatedPlan.Services.Should().NotContain(s => s.Id == serviceA.Id);
    }

    [Fact]
    public async Task DeleteSubscriptionPlan_FailsWhenAssignedToTenantSubscription()
    {
        using var database = new SqliteInMemoryDatabase();
        await using var context = TestDbContextFactory.Create(database.Connection);

        var tenant = new Tenant { OrganizationName = "Acme", Url = "https://acme.example" };
        var plan = new SubscriptionPlan { Title = "Starter" };
        context.Tenants.Add(tenant);
        context.SubscriptionPlans.Add(plan);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        context.TenantSubscriptions.Add(new TenantSubscription
        {
            TenantId = tenant.Id,
            SubscriptionPlanId = plan.Id
        });
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new DeleteSubscriptionPlanCommandHandler(context);
        var response = await handler.Handle(new DeleteSubscriptionPlanCommand(plan.Id), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("Cannot delete subscription plan that is assigned to tenant subscriptions.");
    }

    [Fact]
    public async Task DeleteSubscriptionPlan_RemovesPlan()
    {
        using var database = new SqliteInMemoryDatabase();
        await using var context = TestDbContextFactory.Create(database.Connection);

        var plan = new SubscriptionPlan { Title = "Starter" };
        context.SubscriptionPlans.Add(plan);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new DeleteSubscriptionPlanCommandHandler(context);
        var response = await handler.Handle(new DeleteSubscriptionPlanCommand(plan.Id), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();

        var visible = await context.SubscriptionPlans.SingleOrDefaultAsync(p => p.Id == plan.Id, TestContext.Current.CancellationToken);
        visible.Should().BeNull();
    }
}
