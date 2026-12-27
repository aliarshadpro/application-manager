using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Tenants.Queries;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Tenants.Queries;

public class GetTenantsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ExcludesDefaultTenant()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        context.Tenants.AddRange(
            new Tenant { Id = Guid.NewGuid(), OrganizationName = "default", Url = "https://default.local" },
            new Tenant { Id = Guid.NewGuid(), OrganizationName = "Tenant A", Url = "https://tenant-a.local" });

        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new GetTenantsQueryHandler(context, new TenantMapper());
        var response = await handler.Handle(new GetTenantsQuery(new Request { PageNumber = 1, PageSize = 10 }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.TotalRecords.Should().Be(1);
        response.Result.Data.Should().ContainSingle(t => t.OrganizationName == "Tenant A");

        connection.Dispose();
    }

    [Fact]
    public async Task Handle_WhenSearchProvided_FiltersResults()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        var match = new Tenant { Id = Guid.NewGuid(), OrganizationName = "Match Tenant", Url = "https://match.local" };
        var other = new Tenant { Id = Guid.NewGuid(), OrganizationName = "Other Tenant", Url = "https://other.local" };
        context.Tenants.AddRange(match, other);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new GetTenantsQueryHandler(context, new TenantMapper());
        var response = await handler.Handle(new GetTenantsQuery(new Request { PageNumber = 1, PageSize = 10, Search = "Match" }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.TotalRecords.Should().Be(1);
        response.Result.Data.Should().ContainSingle(t => t.Id == match.Id);

        connection.Dispose();
    }
}
