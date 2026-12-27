using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Tenants.Queries;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Tenants.Queries;

public class GetTenantQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new GetTenantQueryHandler(context, new TenantMapper());

            var response = await handler.Handle(new GetTenantQuery(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Tenant not found.");
        }
    }

    [Fact]
    public async Task Handle_WhenFound_ReturnsTenant()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var tenant = new Tenant { Id = Guid.NewGuid(), OrganizationName = "Tenant", Url = "https://tenant.local" };
            context.Tenants.Add(tenant);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetTenantQueryHandler(context, new TenantMapper());

            var response = await handler.Handle(new GetTenantQuery(tenant.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.OrganizationName.Should().Be("Tenant");
        }
    }
}
