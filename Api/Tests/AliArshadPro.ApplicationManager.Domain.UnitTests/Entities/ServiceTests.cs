using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Domain.UnitTests.Entities;

public class ServiceTests
{
    [Fact]
    public void Constructor_InitializesCollections()
    {
        var entity = new Service();

        entity.Permissions.Should().NotBeNull();
        entity.Permissions.Should().BeEmpty();
        entity.SubscriptionPlans.Should().NotBeNull();
        entity.SubscriptionPlans.Should().BeEmpty();
        entity.Routes.Should().NotBeNull();
        entity.Routes.Should().BeEmpty();
    }
}
