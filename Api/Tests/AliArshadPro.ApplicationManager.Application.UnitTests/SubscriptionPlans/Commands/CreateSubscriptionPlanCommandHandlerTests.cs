using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Commands;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.SubscriptionPlans.Commands;

public class CreateSubscriptionPlanCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenValid_CreatesPlanWithServices()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
            var service = new Service { Id = Guid.NewGuid(), ApplicationId = app.Id, Title = "Service" };
            context.Applications.Add(app);
            context.Services.Add(service);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new CreateSubscriptionPlanCommandHandler(context, new Application.Mappings.SubscriptionPlanMapper());

            var request = new CreateSubscriptionPlanRequest
            {
                Title = "Plan",
                ServiceIds = [service.Id]
            };
            var response = await handler.Handle(new CreateSubscriptionPlanCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            var created = await context.SubscriptionPlans.Include(p => p.Services).SingleAsync(p => p.Title == "Plan", TestContext.Current.CancellationToken);
            created.Services.Should().ContainSingle(s => s.Id == service.Id);
        }
    }
}
