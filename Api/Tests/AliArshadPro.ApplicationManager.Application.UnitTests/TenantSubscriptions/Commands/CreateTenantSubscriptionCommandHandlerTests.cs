using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Commands;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.TenantSubscriptions.Commands;

public class CreateTenantSubscriptionCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenPlanIdEmpty_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new CreateTenantSubscriptionCommandHandler(
                context,
                new TestTenantService(Guid.NewGuid()),
                new TenantSubscriptionMapper(),
                new Application.Mappings.SubscriptionPlanMapper());

            var request = new CreateTenantSubscriptionRequest { SubscriptionPlanId = Guid.Empty };
            var response = await handler.Handle(new CreateTenantSubscriptionCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Subscription plan ID is required.");
        }
    }

    [Fact]
    public async Task Handle_WhenPlanNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new CreateTenantSubscriptionCommandHandler(
                context,
                new TestTenantService(Guid.NewGuid()),
                new TenantSubscriptionMapper(),
                new Application.Mappings.SubscriptionPlanMapper());

            var request = new CreateTenantSubscriptionRequest { SubscriptionPlanId = Guid.NewGuid() };
            var response = await handler.Handle(new CreateTenantSubscriptionCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Subscription plan not found.");
        }
    }

    [Fact]
    public async Task Handle_WhenAlreadySubscribed_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var tenantId = Guid.NewGuid();
            var plan = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Plan" };
            context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            context.SubscriptionPlans.Add(plan);
            context.TenantSubscriptions.Add(new TenantSubscription
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                SubscriptionPlanId = plan.Id,
                StartsAt = DateTime.UtcNow
            });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new CreateTenantSubscriptionCommandHandler(
                context,
                new TestTenantService(tenantId),
                new TenantSubscriptionMapper(),
                new Application.Mappings.SubscriptionPlanMapper());

            var request = new CreateTenantSubscriptionRequest { SubscriptionPlanId = plan.Id };
            var response = await handler.Handle(new CreateTenantSubscriptionCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Tenant already has a subscription for this plan.");
        }
    }

    [Fact]
    public async Task Handle_WhenValid_CreatesSubscription()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var tenantId = Guid.NewGuid();
            var plan = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Plan" };
            context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            context.SubscriptionPlans.Add(plan);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new CreateTenantSubscriptionCommandHandler(
                context,
                new TestTenantService(tenantId),
                new TenantSubscriptionMapper(),
                new Application.Mappings.SubscriptionPlanMapper());

            var request = new CreateTenantSubscriptionRequest
            {
                SubscriptionPlanId = plan.Id,
                MaxSeats = 3
            };
            var response = await handler.Handle(new CreateTenantSubscriptionCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.RemainingSeats.Should().Be(3);
        }
    }

    private sealed class TestTenantService(Guid tenantId) : ITenantService
    {
        public Guid TenantId => tenantId;
    }
}
