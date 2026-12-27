using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Validators;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.SubscriptionPlans.Validators;

public class CreateSubscriptionPlanValidatorTests
{
    [Fact]
    public async Task Validate_WhenTitleMissing_ReturnsError()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var validator = new CreateSubscriptionPlanValidator(context);
            var request = new CreateSubscriptionPlanRequest { Title = "" };

            var result = await validator.ValidateAsync(request, TestContext.Current.CancellationToken);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "Title is required");
        }
    }

    [Fact]
    public async Task Validate_WhenTitleDuplicate_ReturnsError()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            context.SubscriptionPlans.Add(new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Plan" });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var validator = new CreateSubscriptionPlanValidator(context);
            var request = new CreateSubscriptionPlanRequest { Title = "Plan" };

            var result = await validator.ValidateAsync(request, TestContext.Current.CancellationToken);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "A subscription plan with this title already exists");
        }
    }

    [Fact]
    public async Task Validate_WhenServiceIdsInvalid_ReturnsError()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var validator = new CreateSubscriptionPlanValidator(context);
            var request = new CreateSubscriptionPlanRequest
            {
                Title = "Plan",
                ServiceIds = [Guid.NewGuid()]
            };

            var result = await validator.ValidateAsync(request, TestContext.Current.CancellationToken);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "One or more selected services do not exist");
        }
    }

    [Fact]
    public async Task Validate_WhenValid_ReturnsSuccess()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
            var service = new Service { Id = Guid.NewGuid(), Title = "Service", ApplicationId = app.Id };
            context.Applications.Add(app);
            context.Services.Add(service);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var validator = new CreateSubscriptionPlanValidator(context);
            var request = new CreateSubscriptionPlanRequest
            {
                Title = "Plan",
                ServiceIds = [service.Id]
            };

            var result = await validator.ValidateAsync(request, TestContext.Current.CancellationToken);

            result.IsValid.Should().BeTrue();
        }
    }
}
