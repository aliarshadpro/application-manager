using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Roles.Queries;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Roles.Queries;

public class GetRoleQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenMissing_ReturnsFailure()
    {
        using var identity = TestIdentityFactory.Create();
        var handler = new GetRoleQueryHandler(identity.RoleManager, new RoleMapper());

        var response = await handler.Handle(new GetRoleQuery(Guid.NewGuid()), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("Role not found.");
    }

    [Fact]
    public async Task Handle_WhenFound_ReturnsRole()
    {
        using var identity = TestIdentityFactory.Create();
        var role = new ApplicationRole
        {
            Id = Guid.NewGuid(),
            Name = "AliArshadPro.ApplicationManager",
            NormalizedName = "MANAGER",
            TenantId = Guid.NewGuid()
        };

        identity.Context.Tenants.Add(new Tenant
        {
            Id = role.TenantId,
            OrganizationName = "Tenant",
            Url = "https://tenant.local"
        });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        await identity.RoleManager.CreateAsync(role);

        var handler = new GetRoleQueryHandler(identity.RoleManager, new RoleMapper());
        var response = await handler.Handle(new GetRoleQuery(role.Id), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.Id.Should().Be(role.Id);
    }
}
