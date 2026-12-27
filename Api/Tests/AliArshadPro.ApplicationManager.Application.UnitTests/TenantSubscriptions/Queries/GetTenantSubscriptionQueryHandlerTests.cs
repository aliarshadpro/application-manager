using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Queries;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.TenantSubscriptions.Queries;

public class GetTenantSubscriptionQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var tenantId = Guid.NewGuid();
            context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetTenantSubscriptionQueryHandler(
                context,
                new TestTenantService(tenantId),
                new TenantSubscriptionMapper(),
                new Application.Mappings.SubscriptionPlanMapper());

            var response = await handler.Handle(new GetTenantSubscriptionQuery(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Tenant subscription not found.");
        }
    }

    [Fact]
    public async Task Handle_WhenFound_ReturnsSubscriptionWithSeatCounts()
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
                StartsAt = DateTime.UtcNow.AddDays(-1),
                MaxSeats = 3
            };
            context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            context.SubscriptionPlans.Add(plan);
            context.TenantSubscriptions.Add(subscription);
            context.Users.Add(new ApplicationUser { Id = Guid.NewGuid(), DisplayName = "User", TenantId = tenantId, TenantSubscriptionId = subscription.Id });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetTenantSubscriptionQueryHandler(
                context,
                new TestTenantService(tenantId),
                new TenantSubscriptionMapper(),
                new Application.Mappings.SubscriptionPlanMapper());

            var response = await handler.Handle(new GetTenantSubscriptionQuery(subscription.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.AssignedSeats.Should().Be(1);
            response.Result.RemainingSeats.Should().Be(2);
        }
    }

    private sealed class TestTenantService(Guid tenantId) : ITenantService
    {
        public Guid TenantId => tenantId;
    }
}
