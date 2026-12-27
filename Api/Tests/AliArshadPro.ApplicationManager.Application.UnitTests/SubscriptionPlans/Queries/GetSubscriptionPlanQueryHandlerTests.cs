using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Queries;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.SubscriptionPlans.Queries;

public class GetSubscriptionPlanQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new GetSubscriptionPlanQueryHandler(
                context,
                new Application.Mappings.SubscriptionPlanMapper(),
                new ServiceMapper());

            var response = await handler.Handle(new GetSubscriptionPlanQuery(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Subscription plan not found.");
        }
    }

    [Fact]
    public async Task Handle_WhenFound_ReturnsSubscriptionPlan()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var plan = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Plan" };
            var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
            var service = new Service { Id = Guid.NewGuid(), ApplicationId = app.Id, Title = "Service" };
            plan.Services.Add(service);

            context.Applications.Add(app);
            context.Services.Add(service);
            context.SubscriptionPlans.Add(plan);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetSubscriptionPlanQueryHandler(
                context,
                new Application.Mappings.SubscriptionPlanMapper(),
                new ServiceMapper());

            var response = await handler.Handle(new GetSubscriptionPlanQuery(plan.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Should().NotBeNull();
            response.Result!.Title.Should().Be("Plan");
            response.Result.Services.Should().ContainSingle(s => s.Id == service.Id);
        }
    }
}
