using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Domain.UnitTests.Entities;

public class TenantSubscriptionTests
{
    [Fact]
    public void Constructor_InitializesCollectionsAndDefaults()
    {
        var before = DateTime.UtcNow;
        var entity = new TenantSubscription();
        var after = DateTime.UtcNow;

        entity.AssignedUsers.Should().NotBeNull();
        entity.AssignedUsers.Should().BeEmpty();
        entity.ExpiresAt.Should().BeNull();
        entity.MaxSeats.Should().BeNull();
        entity.StartsAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }
}
