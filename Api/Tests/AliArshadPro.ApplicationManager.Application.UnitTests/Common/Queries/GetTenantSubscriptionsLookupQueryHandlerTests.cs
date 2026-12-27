using AliArshadPro.ApplicationManager.Application.Common.Queries;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Common.Queries;

public class GetTenantSubscriptionsLookupQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsAvailableSubscriptionsWithSeatCounts()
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
                MaxSeats = 2
            };
            context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            context.SubscriptionPlans.Add(plan);
            context.TenantSubscriptions.Add(subscription);
            context.Users.Add(new ApplicationUser { Id = Guid.NewGuid(), DisplayName = "User", TenantId = tenantId, TenantSubscriptionId = subscription.Id });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetTenantSubscriptionsLookupQueryHandler(context, new TestTenantService(tenantId));

            var response = await handler.Handle(new GetTenantSubscriptionsLookupQuery(), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Should().ContainSingle();
            response.Result[0].Description.Should().Contain("Seats: 1/2");
        }
    }

    private sealed class TestTenantService(Guid tenantId) : ITenantService
    {
        public Guid TenantId => tenantId;
    }
}
