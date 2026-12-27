using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Application.Tenants.Dto;
using AliArshadPro.ApplicationManager.Application.TenantSubscriptions.Dto;
using AliArshadPro.ApplicationManager.Application.Users.Dto;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Users.Dto;

public class UserDtoTests
{
    [Fact]
    public void UserDto_CanSetAndReadProperties()
    {
        var tenantId = Guid.NewGuid();
        var subscriptionId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow.AddDays(-1);
        var updatedAt = DateTime.UtcNow;

        var dto = new UserDto
        {
            Id = Guid.NewGuid(),
            FirstName = "First",
            LastName = "Last",
            DisplayName = "Display",
            TenantId = tenantId,
            Tenant = new TenantDto { Id = tenantId, OrganizationName = "Tenant", Url = "https://tenant.local" },
            TenantSubscriptionId = subscriptionId,
            TenantSubscription = new TenantSubscriptionDto { Id = subscriptionId },
            SubscriptionPlan = new SubscriptionPlanDto { Id = Guid.NewGuid(), Title = "Plan" },
            Permissions = [new PermissionDto { Id = Guid.NewGuid(), Name = "Read" }],
            LastLogin = DateTime.UtcNow.AddHours(-2),
            UserName = "user",
            Email = "user@example.com",
            PhoneNumber = "555-2222",
            ProfilePicture = "pic.png",
            CreatedAt = createdAt,
            UpdatedAt = updatedAt,
            LastPasswordChangeDate = DateTime.UtcNow.AddDays(-10),
            EmailConfirmed = true,
            PhoneNumberConfirmed = true,
            TwoFactorEnabled = true,
            LockoutEnd = DateTimeOffset.UtcNow.AddMinutes(5),
            LockoutEnabled = false,
            AccessFailedCount = 1,
            Roles = [new RoleDto { Id = Guid.NewGuid(), Name = "Admin" }]
        };

        dto.FirstName.Should().Be("First");
        dto.LastName.Should().Be("Last");
        dto.DisplayName.Should().Be("Display");
        dto.TenantId.Should().Be(tenantId);
        dto.Tenant.Should().NotBeNull();
        dto.TenantSubscriptionId.Should().Be(subscriptionId);
        dto.TenantSubscription.Should().NotBeNull();
        dto.SubscriptionPlan.Should().NotBeNull();
        dto.Permissions.Should().ContainSingle(p => p.Name == "Read");
        dto.UserName.Should().Be("user");
        dto.Email.Should().Be("user@example.com");
        dto.PhoneNumber.Should().Be("555-2222");
        dto.ProfilePicture.Should().Be("pic.png");
        dto.CreatedAt.Should().Be(createdAt);
        dto.UpdatedAt.Should().Be(updatedAt);
        dto.EmailConfirmed.Should().BeTrue();
        dto.PhoneNumberConfirmed.Should().BeTrue();
        dto.TwoFactorEnabled.Should().BeTrue();
        dto.LockoutEnabled.Should().BeFalse();
        dto.AccessFailedCount.Should().Be(1);
        dto.Roles.Should().ContainSingle(r => r.Name == "Admin");
    }
}
