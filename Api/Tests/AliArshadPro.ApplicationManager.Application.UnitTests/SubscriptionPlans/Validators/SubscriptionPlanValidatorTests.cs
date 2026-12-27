using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Commands;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Validators;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.SubscriptionPlans.Validators;

public class SubscriptionPlanValidatorTests
{
    [Fact]
    public async Task UpdateValidator_WhenIdMissing_ReturnsError()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var validator = new UpdateSubscriptionPlanValidator(context);
            var request = new UpdateSubscriptionPlanRequest { Title = "Plan" };

            var result = await validator.ValidateAsync(request, TestContext.Current.CancellationToken);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "Id is required");
        }
    }

    [Fact]
    public async Task UpdateValidator_WhenPlanMissing_ReturnsError()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var validator = new UpdateSubscriptionPlanValidator(context);
            var request = new UpdateSubscriptionPlanRequest { Id = Guid.NewGuid(), Title = "Plan" };

            var result = await validator.ValidateAsync(request, TestContext.Current.CancellationToken);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "Subscription plan not found");
        }
    }

    [Fact]
    public async Task UpdateValidator_WhenValid_ReturnsSuccess()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var plan = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Plan" };
            context.SubscriptionPlans.Add(plan);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var validator = new UpdateSubscriptionPlanValidator(context);
            var request = new UpdateSubscriptionPlanRequest { Id = plan.Id, Title = "New Plan" };

            var result = await validator.ValidateAsync(request, TestContext.Current.CancellationToken);

            result.IsValid.Should().BeTrue();
        }
    }

    [Fact]
    public async Task DeleteValidator_WhenPlanMissing_ReturnsError()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var validator = new DeleteSubscriptionPlanValidator(context);
            var command = new DeleteSubscriptionPlanCommand(Guid.NewGuid());

            var result = await validator.ValidateAsync(command, TestContext.Current.CancellationToken);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "Subscription plan not found");
        }
    }

    [Fact]
    public async Task DeleteValidator_WhenAssigned_ReturnsError()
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
                StartsAt = DateTime.UtcNow.AddDays(-1)
            };
            context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            context.SubscriptionPlans.Add(plan);
            context.TenantSubscriptions.Add(subscription);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var validator = new DeleteSubscriptionPlanValidator(context);
            var command = new DeleteSubscriptionPlanCommand(plan.Id);

            var result = await validator.ValidateAsync(command, TestContext.Current.CancellationToken);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "Cannot delete subscription plan that is assigned to tenant subscriptions");
        }
    }

    [Fact]
    public async Task DeleteValidator_WhenValid_ReturnsSuccess()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var plan = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Plan" };
            context.SubscriptionPlans.Add(plan);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var validator = new DeleteSubscriptionPlanValidator(context);
            var command = new DeleteSubscriptionPlanCommand(plan.Id);

            var result = await validator.ValidateAsync(command, TestContext.Current.CancellationToken);

            result.IsValid.Should().BeTrue();
        }
    }
}
