using AliArshadPro.ApplicationManager.Application.Common.Queries;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Common.Queries;

public class GetTenantsLookupQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsActiveTenantsOnly()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var active = new Tenant { Id = Guid.NewGuid(), OrganizationName = "Active", Url = "https://a", IsActive = true, IsDeleted = false };
            var inactive = new Tenant { Id = Guid.NewGuid(), OrganizationName = "Inactive", Url = "https://i", IsActive = false, IsDeleted = false };
            var deleted = new Tenant { Id = Guid.NewGuid(), OrganizationName = "Deleted", Url = "https://d", IsActive = true, IsDeleted = true };
            context.Tenants.AddRange(active, inactive, deleted);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetTenantsLookupQueryHandler(context);

            var response = await handler.Handle(new GetTenantsLookupQuery(), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Should().ContainSingle(r => r.Id == active.Id);
        }
    }
}
