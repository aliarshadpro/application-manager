using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Commands;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.SubscriptionPlans.Commands;

public class DeleteSubscriptionPlanCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new DeleteSubscriptionPlanCommandHandler(context);

            var response = await handler.Handle(new DeleteSubscriptionPlanCommand(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Subscription plan not found.");
        }
    }

    [Fact]
    public async Task Handle_WhenAssigned_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var tenantId = Guid.NewGuid();
            var plan = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Plan" };
            context.SubscriptionPlans.Add(plan);
            context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            context.TenantSubscriptions.Add(new TenantSubscription
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                SubscriptionPlanId = plan.Id,
                StartsAt = DateTime.UtcNow
            });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new DeleteSubscriptionPlanCommandHandler(context);

            var response = await handler.Handle(new DeleteSubscriptionPlanCommand(plan.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Cannot delete subscription plan that is assigned to tenant subscriptions.");
        }
    }

    [Fact]
    public async Task Handle_WhenValid_DeletesPlan()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var plan = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Plan" };
            context.SubscriptionPlans.Add(plan);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new DeleteSubscriptionPlanCommandHandler(context);

            var response = await handler.Handle(new DeleteSubscriptionPlanCommand(plan.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            (await context.SubscriptionPlans.AnyAsync(sp => sp.Id == plan.Id, TestContext.Current.CancellationToken)).Should().BeFalse();
        }
    }
}
