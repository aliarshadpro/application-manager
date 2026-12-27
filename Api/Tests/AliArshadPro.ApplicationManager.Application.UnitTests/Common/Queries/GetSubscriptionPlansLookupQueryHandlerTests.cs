using AliArshadPro.ApplicationManager.Application.Common.Queries;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Common.Queries;

public class GetSubscriptionPlansLookupQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsActivePlansOnly()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var active = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Active Plan", IsActive = true, IsDeleted = false };
            var inactive = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Inactive Plan", IsActive = false, IsDeleted = false };
            var deleted = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Deleted Plan", IsActive = true, IsDeleted = true };
            context.SubscriptionPlans.AddRange(active, inactive, deleted);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetSubscriptionPlansLookupQueryHandler(context);

            var response = await handler.Handle(new GetSubscriptionPlansLookupQuery(), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Should().ContainSingle(r => r.Id == active.Id);
        }
    }
}
