using AliArshadPro.ApplicationManager.Application.CurrentUsers;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Users.Queries;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using Moq;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Users.Queries;

public class GetCurrentLoggedInUserQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsCurrentUserSnapshot()
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "user@example.com",
            UserName = "user",
            DisplayName = "User",
            TenantId = Guid.NewGuid()
        };
        var role = new ApplicationRole { Id = Guid.NewGuid(), Name = "Admin", NormalizedName = "ADMIN" };
        var tenant = new Tenant { Id = user.TenantId, OrganizationName = "Tenant", Url = "https://tenant.local" };
        var subscriptionPlan = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Plan" };
        var tenantSubscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            SubscriptionPlanId = subscriptionPlan.Id,
            StartsAt = DateTime.UtcNow
        };
        user.Tenant = tenant;
        user.TenantSubscriptionId = tenantSubscription.Id;
        user.TenantSubscription = tenantSubscription;

        var loggedInUserService = new Mock<ILoggedInUserService>();
        loggedInUserService.Setup(x => x.GetCurrentUserAsync()).ReturnsAsync(user);
        loggedInUserService.Setup(x => x.GetCurrentUserRolesAsync()).ReturnsAsync(new[] { role });
        loggedInUserService.Setup(x => x.GetCurrentUserPermissionValuesAsync()).ReturnsAsync(new[] { "permissions.read" });
        loggedInUserService.Setup(x => x.GetCurrentUserTenantAsync()).ReturnsAsync(tenant);
        loggedInUserService.Setup(x => x.GetCurrentUserTenantSubscriptionAsync()).ReturnsAsync(tenantSubscription);
        loggedInUserService.Setup(x => x.GetCurrentUserSubscriptionAsync()).ReturnsAsync(subscriptionPlan);

        var handler = new GetCurrentLoggedInUserQueryHandler(
            loggedInUserService.Object,
            new UserMapper(),
            new RoleMapper(),
            new TenantMapper(),
            new Application.Mappings.SubscriptionPlanMapper(),
            new TenantSubscriptionMapper());

        var response = await handler.Handle(new GetCurrentLoggedInUserQuery(), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.Email.Should().Be("user@example.com");
        response.Result.Roles.Should().ContainSingle(r => r.Name == "Admin");
        response.Result.Permissions.Should().Contain("permissions.read");
        response.Result.Tenant.OrganizationName.Should().Be("Tenant");
        response.Result.SubscriptionPlan!.Title.Should().Be("Plan");
    }
}
