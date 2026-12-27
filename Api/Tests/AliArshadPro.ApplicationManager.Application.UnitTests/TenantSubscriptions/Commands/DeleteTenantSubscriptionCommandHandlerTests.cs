using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Commands;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.TenantSubscriptions.Commands;

public class DeleteTenantSubscriptionCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new DeleteTenantSubscriptionCommandHandler(context, new TestTenantService(Guid.NewGuid()));

            var response = await handler.Handle(new DeleteTenantSubscriptionCommand(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Tenant subscription not found.");
        }
    }

    [Fact]
    public async Task Handle_WhenHasUsers_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var tenantId = Guid.NewGuid();
            var plan = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Plan" };
            var subscription = new TenantSubscription
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                SubscriptionPlanId = plan.Id,
                SubscriptionPlan = plan,
                StartsAt = DateTime.UtcNow.AddDays(-1)
            };
            context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            context.SubscriptionPlans.Add(plan);
            context.TenantSubscriptions.Add(subscription);
            context.Users.Add(new ApplicationUser { Id = Guid.NewGuid(), DisplayName = "User", TenantId = tenantId, TenantSubscriptionId = subscription.Id });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new DeleteTenantSubscriptionCommandHandler(context, new TestTenantService(tenantId));

            var response = await handler.Handle(new DeleteTenantSubscriptionCommand(subscription.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Cannot delete tenant subscription that is assigned to users.");
        }
    }

    [Fact]
    public async Task Handle_WhenValid_DeletesSubscription()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var tenantId = Guid.NewGuid();
            var plan = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Plan" };
            var subscription = new TenantSubscription
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                SubscriptionPlanId = plan.Id,
                SubscriptionPlan = plan,
                StartsAt = DateTime.UtcNow.AddDays(-1)
            };
            context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            context.SubscriptionPlans.Add(plan);
            context.TenantSubscriptions.Add(subscription);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new DeleteTenantSubscriptionCommandHandler(context, new TestTenantService(tenantId));

            var response = await handler.Handle(new DeleteTenantSubscriptionCommand(subscription.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            var deleted = await context.TenantSubscriptions.IgnoreQueryFilters().SingleAsync(ts => ts.Id == subscription.Id, TestContext.Current.CancellationToken);
            deleted.IsDeleted.Should().BeTrue();
        }
    }

    private sealed class TestTenantService(Guid tenantId) : ITenantService
    {
        public Guid TenantId => tenantId;
    }
}
