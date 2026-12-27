using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Domain.UnitTests.Entities;

public class TenantTests
{
    [Fact]
    public void Constructor_InitializesCollectionsAndDefaults()
    {
        var entity = new Tenant();

        entity.Configurations.Should().NotBeNull();
        entity.Configurations.Should().BeEmpty();
        entity.Users.Should().NotBeNull();
        entity.Users.Should().BeEmpty();
        entity.Roles.Should().NotBeNull();
        entity.Roles.Should().BeEmpty();
        entity.TenantSubscriptions.Should().NotBeNull();
        entity.TenantSubscriptions.Should().BeEmpty();
    }
}
