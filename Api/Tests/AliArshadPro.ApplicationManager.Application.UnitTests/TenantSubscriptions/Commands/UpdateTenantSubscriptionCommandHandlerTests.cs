using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Commands;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.TenantSubscriptions.Commands;

public class UpdateTenantSubscriptionCommandHandlerTests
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

            var handler = new UpdateTenantSubscriptionCommandHandler(
                context,
                new TestTenantService(tenantId),
                new TenantSubscriptionMapper(),
                new Application.Mappings.SubscriptionPlanMapper());

            var request = new UpdateTenantSubscriptionRequest { Id = Guid.NewGuid() };
            var response = await handler.Handle(new UpdateTenantSubscriptionCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Tenant subscription not found.");
        }
    }

    [Fact]
    public async Task Handle_WhenMaxSeatsInvalid_ReturnsFailure()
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

            var handler = new UpdateTenantSubscriptionCommandHandler(
                context,
                new TestTenantService(tenantId),
                new TenantSubscriptionMapper(),
                new Application.Mappings.SubscriptionPlanMapper());

            var request = new UpdateTenantSubscriptionRequest { Id = subscription.Id, MaxSeats = 0 };
            var response = await handler.Handle(new UpdateTenantSubscriptionCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Max seats must be greater than zero when provided.");
        }
    }

    [Fact]
    public async Task Handle_WhenExpirationBeforeStart_ReturnsFailure()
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
                StartsAt = DateTime.UtcNow.AddDays(1)
            };
            context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            context.SubscriptionPlans.Add(plan);
            context.TenantSubscriptions.Add(subscription);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new UpdateTenantSubscriptionCommandHandler(
                context,
                new TestTenantService(tenantId),
                new TenantSubscriptionMapper(),
                new Application.Mappings.SubscriptionPlanMapper());

            var request = new UpdateTenantSubscriptionRequest
            {
                Id = subscription.Id,
                ExpiresAt = subscription.StartsAt
            };
            var response = await handler.Handle(new UpdateTenantSubscriptionCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Expiration date must be after the start date.");
        }
    }

    [Fact]
    public async Task Handle_WhenMaxSeatsBelowAssignments_ReturnsFailure()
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
                MaxSeats = 5
            };
            context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            context.SubscriptionPlans.Add(plan);
            context.TenantSubscriptions.Add(subscription);
            context.Users.AddRange(
                new ApplicationUser { Id = Guid.NewGuid(), DisplayName = "User 1", TenantId = tenantId, TenantSubscriptionId = subscription.Id },
                new ApplicationUser { Id = Guid.NewGuid(), DisplayName = "User 2", TenantId = tenantId, TenantSubscriptionId = subscription.Id });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new UpdateTenantSubscriptionCommandHandler(
                context,
                new TestTenantService(tenantId),
                new TenantSubscriptionMapper(),
                new Application.Mappings.SubscriptionPlanMapper());

            var request = new UpdateTenantSubscriptionRequest { Id = subscription.Id, MaxSeats = 1 };
            var response = await handler.Handle(new UpdateTenantSubscriptionCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
        }
    }

    [Fact]
    public async Task Handle_WhenValidRequest_UpdatesSubscription()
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
                StartsAt = DateTime.UtcNow.AddDays(-5),
                MaxSeats = 10
            };
            context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            context.SubscriptionPlans.Add(plan);
            context.TenantSubscriptions.Add(subscription);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new UpdateTenantSubscriptionCommandHandler(
                context,
                new TestTenantService(tenantId),
                new TenantSubscriptionMapper(),
                new Application.Mappings.SubscriptionPlanMapper());

            var newStart = DateTime.UtcNow.AddDays(-2);
            var newEnd = DateTime.UtcNow.AddDays(10);
            var request = new UpdateTenantSubscriptionRequest
            {
                Id = subscription.Id,
                StartsAt = newStart,
                ExpiresAt = newEnd,
                MaxSeats = 20
            };

            var response = await handler.Handle(new UpdateTenantSubscriptionCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Should().NotBeNull();
            response.Result!.MaxSeats.Should().Be(20);
            response.Result.AssignedSeats.Should().Be(0);
            response.Result.RemainingSeats.Should().Be(20);
        }
    }

    private sealed class TestTenantService(Guid tenantId) : ITenantService
    {
        public Guid TenantId => tenantId;
    }
}
