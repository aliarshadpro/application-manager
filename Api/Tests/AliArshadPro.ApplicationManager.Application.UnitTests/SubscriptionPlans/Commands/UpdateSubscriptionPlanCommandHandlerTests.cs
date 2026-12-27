using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Commands;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.SubscriptionPlans.Commands;

public class UpdateSubscriptionPlanCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenPlanNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new UpdateSubscriptionPlanCommandHandler(context, new Application.Mappings.SubscriptionPlanMapper());

            var request = new UpdateSubscriptionPlanRequest { Id = Guid.NewGuid(), Title = "Updated" };
            var response = await handler.Handle(new UpdateSubscriptionPlanCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Subscription plan not found.");
        }
    }

    [Fact]
    public async Task Handle_WhenValid_UpdatesTitleAndServices()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
            var service = new Service { Id = Guid.NewGuid(), ApplicationId = app.Id, Title = "Service" };
            var plan = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Plan" };
            context.Applications.Add(app);
            context.Services.Add(service);
            context.SubscriptionPlans.Add(plan);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new UpdateSubscriptionPlanCommandHandler(context, new Application.Mappings.SubscriptionPlanMapper());

            var request = new UpdateSubscriptionPlanRequest
            {
                Id = plan.Id,
                Title = "Updated",
                ServiceIds = [service.Id]
            };
            var response = await handler.Handle(new UpdateSubscriptionPlanCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            var updated = await context.SubscriptionPlans.Include(p => p.Services).SingleAsync(p => p.Id == plan.Id, TestContext.Current.CancellationToken);
            updated.Title.Should().Be("Updated");
            updated.Services.Should().ContainSingle(s => s.Id == service.Id);
        }
    }
}
