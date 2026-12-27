using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Roles.Queries;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using Moq;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Roles.Queries;

public class GetRolesQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsOnlyTenantRoles()
    {
        using var identity = TestIdentityFactory.Create();
        var tenantId = Guid.NewGuid();
        var otherTenantId = Guid.NewGuid();

        identity.Context.Tenants.AddRange(
            new Tenant { Id = tenantId, OrganizationName = "Tenant A", Url = "https://tenant-a.local" },
            new Tenant { Id = otherTenantId, OrganizationName = "Tenant B", Url = "https://tenant-b.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        await identity.RoleManager.CreateAsync(new ApplicationRole
        {
            Id = Guid.NewGuid(),
            Name = "Admin",
            NormalizedName = "ADMIN",
            TenantId = tenantId
        });

        await identity.RoleManager.CreateAsync(new ApplicationRole
        {
            Id = Guid.NewGuid(),
            Name = "Other",
            NormalizedName = "OTHER",
            TenantId = otherTenantId
        });

        var tenantService = new Mock<ITenantService>();
        tenantService.SetupGet(t => t.TenantId).Returns(tenantId);

        var handler = new GetRolesQueryHandler(identity.RoleManager, tenantService.Object, new RoleMapper());
        var response = await handler.Handle(new GetRolesQuery(new Request { PageNumber = 1, PageSize = 10 }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.TotalRecords.Should().Be(1);
        response.Result.Data.Should().ContainSingle(r => r.Name == "Admin");
    }

    [Fact]
    public async Task Handle_WhenSearchProvided_FiltersAndIgnoresNullNames()
    {
        using var identity = TestIdentityFactory.Create();
        var tenantId = Guid.NewGuid();

        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant A", Url = "https://tenant-a.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        identity.Context.Roles.AddRange(
            new ApplicationRole { Id = Guid.NewGuid(), Name = "Match", TenantId = tenantId },
            new ApplicationRole { Id = Guid.NewGuid(), Name = null, TenantId = tenantId });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var tenantService = new Mock<ITenantService>();
        tenantService.SetupGet(t => t.TenantId).Returns(tenantId);

        var handler = new GetRolesQueryHandler(identity.RoleManager, tenantService.Object, new RoleMapper());
        var response = await handler.Handle(new GetRolesQuery(new Request { PageNumber = 1, PageSize = 10, Search = "Match" }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.TotalRecords.Should().Be(1);
        response.Result.Data.Should().ContainSingle(r => r.Name == "Match");
    }
}
