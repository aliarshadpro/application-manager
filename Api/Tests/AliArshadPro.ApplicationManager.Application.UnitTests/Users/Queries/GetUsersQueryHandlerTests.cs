using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Users.Queries;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Users.Queries;

public class GetUsersQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsTenantUsersOrderedByCreatedDate()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        var otherTenantId = Guid.NewGuid();
        identity.Context.Tenants.AddRange(
            new Tenant { Id = tenantId, OrganizationName = "Tenant A", Url = "https://tenant-a.local" },
            new Tenant { Id = otherTenantId, OrganizationName = "Tenant B", Url = "https://tenant-b.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var userOld = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "old@a.local",
            UserName = "old",
            DisplayName = "Old",
            TenantId = tenantId,
            CreatedDate = DateTime.UtcNow.AddDays(-2)
        };
        var userNew = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "new@a.local",
            UserName = "new",
            DisplayName = "New",
            TenantId = tenantId,
            CreatedDate = DateTime.UtcNow
        };
        var otherUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "other@b.local",
            UserName = "other",
            DisplayName = "Other",
            TenantId = otherTenantId,
            CreatedDate = DateTime.UtcNow
        };

        (await identity.UserManager.CreateAsync(userOld, "Password1")).Succeeded.Should().BeTrue();
        (await identity.UserManager.CreateAsync(userNew, "Password1")).Succeeded.Should().BeTrue();
        (await identity.UserManager.CreateAsync(otherUser, "Password1")).Succeeded.Should().BeTrue();

        identity.Context.ChangeTracker.Clear();
        var handler = new GetUsersQueryHandler(identity.UserManager, new TestTenantService(tenantId), new UserMapper());

        var response = await handler.Handle(new GetUsersQuery(new Request()), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.Data.Select(u => u.Email).Should().ContainInOrder("new@a.local", "old@a.local");
        response.Result.Data.Should().NotContain(u => u.Email == "other@b.local");
    }

    [Fact]
    public async Task Handle_WhenSearchProvided_FiltersResults()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant A", Url = "https://tenant-a.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var userMatch = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "match@a.local",
            UserName = "match-user",
            DisplayName = "Match",
            TenantId = tenantId,
            CreatedDate = DateTime.UtcNow
        };
        var userNoMatch = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "nomatch@a.local",
            UserName = "other-user",
            DisplayName = "NoMatch",
            TenantId = tenantId,
            CreatedDate = DateTime.UtcNow
        };

        (await identity.UserManager.CreateAsync(userMatch, "Password1")).Succeeded.Should().BeTrue();
        (await identity.UserManager.CreateAsync(userNoMatch, "Password1")).Succeeded.Should().BeTrue();

        var handler = new GetUsersQueryHandler(identity.UserManager, new TestTenantService(tenantId), new UserMapper());
        var request = new Request { Search = "match-user", PageNumber = 1, PageSize = 10 };

        var response = await handler.Handle(new GetUsersQuery(request), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.Data.Should().ContainSingle(u => u.UserName == "match-user");
    }

    [Fact]
    public async Task Handle_WhenSearchMatchesFirstOrLastName_ReturnsMatchingUsers()
    {
        using var identity = TestIdentityFactory.Create();

        var tenantId = Guid.NewGuid();
        identity.Context.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = "Tenant A", Url = "https://tenant-a.local" });
        await identity.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var userFirst = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "first@a.local",
            UserName = "first-user",
            FirstName = "FirstMatch",
            LastName = "Last",
            DisplayName = "First",
            TenantId = tenantId,
            CreatedDate = DateTime.UtcNow
        };
        var userLast = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "last@a.local",
            UserName = "last-user",
            FirstName = "Other",
            LastName = "LastMatch",
            DisplayName = "Last",
            TenantId = tenantId,
            CreatedDate = DateTime.UtcNow
        };

        (await identity.UserManager.CreateAsync(userFirst, "Password1")).Succeeded.Should().BeTrue();
        (await identity.UserManager.CreateAsync(userLast, "Password1")).Succeeded.Should().BeTrue();

        var handler = new GetUsersQueryHandler(identity.UserManager, new TestTenantService(tenantId), new UserMapper());
        var response = await handler.Handle(new GetUsersQuery(new Request { Search = "Match", PageNumber = 1, PageSize = 10 }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.Data.Should().Contain(u => u.Email == "first@a.local");
        response.Result.Data.Should().Contain(u => u.Email == "last@a.local");
    }

    private sealed class TestTenantService(Guid tenantId) : ITenantService
    {
        public Guid TenantId => tenantId;
    }
}
