using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Domain.UnitTests.Entities;

public class ApplicationUserTests
{
    [Fact]
    public void Constructor_InitializesCollectionsAndDefaults()
    {
        var before = DateTime.UtcNow;
        var entity = new ApplicationUser();
        var after = DateTime.UtcNow;

        entity.Permissions.Should().NotBeNull();
        entity.Permissions.Should().BeEmpty();
        entity.IsDeleted.Should().BeFalse();
        entity.IsActive.Should().BeTrue();
        entity.CreatedDate.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
        entity.CreatedBy.Should().BeNull();
        entity.ModifiedDate.Should().BeNull();
        entity.ModifiedBy.Should().BeNull();
        entity.LastLogin.Should().BeNull();
        entity.TenantSubscriptionId.Should().BeNull();
        entity.TenantSubscription.Should().BeNull();
    }
}
