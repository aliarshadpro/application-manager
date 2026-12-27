using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Queries;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.TenantSubscriptions.Queries;

public class GetTenantSubscriptionsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsPagedResultsWithSeatCounts()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var tenantId = Guid.NewGuid();
            context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });

            var plan = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Plan" };
            var subscription = new TenantSubscription
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                SubscriptionPlanId = plan.Id,
                SubscriptionPlan = plan,
                StartsAt = DateTime.UtcNow.AddDays(-2),
                MaxSeats = 1
            };
            context.SubscriptionPlans.Add(plan);
            context.TenantSubscriptions.Add(subscription);
            context.Users.Add(new ApplicationUser { Id = Guid.NewGuid(), DisplayName = "User", TenantId = tenantId, TenantSubscriptionId = subscription.Id });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetTenantSubscriptionsQueryHandler(
                context,
                new TestTenantService(tenantId),
                new TenantSubscriptionMapper(),
                new Application.Mappings.SubscriptionPlanMapper());

            var response = await handler.Handle(
                new GetTenantSubscriptionsQuery(new Request { PageNumber = 1, PageSize = 10, Search = null }),
                TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.TotalRecords.Should().Be(1);
            response.Result.Data.Should().ContainSingle();
            response.Result.Data[0].AssignedSeats.Should().Be(1);
            response.Result.Data[0].RemainingSeats.Should().Be(0);
        }
    }

    private sealed class TestTenantService(Guid tenantId) : ITenantService
    {
        public Guid TenantId => tenantId;
    }
}
