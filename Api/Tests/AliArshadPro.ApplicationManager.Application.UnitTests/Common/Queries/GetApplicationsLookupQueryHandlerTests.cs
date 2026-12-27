using AliArshadPro.ApplicationManager.Application.Common.Queries;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Common.Queries;

public class GetApplicationsLookupQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsActiveApplicationsOnly()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var active = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "Active", IsActive = true, IsDeleted = false };
            var inactive = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "Inactive", IsActive = false, IsDeleted = false };
            var deleted = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "Deleted", IsActive = true, IsDeleted = true };
            context.Applications.AddRange(active, inactive, deleted);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetApplicationsLookupQueryHandler(context);

            var response = await handler.Handle(new GetApplicationsLookupQuery(), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Should().ContainSingle(r => r.Id == active.Id);
        }
    }
}
