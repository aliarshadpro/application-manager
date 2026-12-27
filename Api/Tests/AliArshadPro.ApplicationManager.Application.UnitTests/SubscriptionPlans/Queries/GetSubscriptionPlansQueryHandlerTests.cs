using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Queries;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.SubscriptionPlans.Queries;

public class GetSubscriptionPlansQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenSearchProvided_FiltersResults()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            context.SubscriptionPlans.AddRange(
                new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Basic" },
                new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Pro" });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetSubscriptionPlansQueryHandler(context, new Application.Mappings.SubscriptionPlanMapper());

            var response = await handler.Handle(
                new GetSubscriptionPlansQuery(new Request { PageNumber = 1, PageSize = 10, Search = "Pro" }),
                TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Data.Should().ContainSingle(p => p.Title == "Pro");
        }
    }
}
