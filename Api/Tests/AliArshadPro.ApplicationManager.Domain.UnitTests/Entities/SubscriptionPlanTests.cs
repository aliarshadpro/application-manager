using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Domain.UnitTests.Entities;

public class SubscriptionPlanTests
{
    [Fact]
    public void Constructor_InitializesCollections()
    {
        var entity = new SubscriptionPlan();

        entity.Services.Should().NotBeNull();
        entity.Services.Should().BeEmpty();
        entity.TenantSubscriptions.Should().NotBeNull();
        entity.TenantSubscriptions.Should().BeEmpty();
    }
}
