using AliArshadPro.ApplicationManager.Application.Common.Queries;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Common.Queries;

public class GetRolesLookupQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsRolesForCurrentTenant()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var tenantId = Guid.NewGuid();
            var otherTenantId = Guid.NewGuid();
            context.Tenants.AddRange(
                new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" },
                new Tenant { Id = otherTenantId, OrganizationName = "Other", Url = "https://other.local" });
            context.Roles.Add(new ApplicationRole { Id = Guid.NewGuid(), Name = "Admin", TenantId = tenantId });
            context.Roles.Add(new ApplicationRole { Id = Guid.NewGuid(), Name = "Other", TenantId = otherTenantId });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetRolesLookupQueryHandler(context, new TestTenantService(tenantId));

            var response = await handler.Handle(new GetRolesLookupQuery(null), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Should().ContainSingle(x => x.Name == "Admin");
        }
    }

    [Fact]
    public async Task Handle_WhenTenantIdDoesNotMatchCurrent_ReturnsEmpty()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var tenantId = Guid.NewGuid();
            context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" });
            context.Roles.Add(new ApplicationRole { Id = Guid.NewGuid(), Name = "Admin", TenantId = tenantId });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetRolesLookupQueryHandler(context, new TestTenantService(tenantId));

            var response = await handler.Handle(new GetRolesLookupQuery(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Should().BeEmpty();
        }
    }

    private sealed class TestTenantService(Guid tenantId) : ITenantService
    {
        public Guid TenantId => tenantId;
    }
}
