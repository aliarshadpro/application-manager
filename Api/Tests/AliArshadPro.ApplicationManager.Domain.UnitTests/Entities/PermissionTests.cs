using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Domain.UnitTests.Entities;

public class PermissionTests
{
    [Fact]
    public void Constructor_InitializesCollectionsAndDefaults()
    {
        var entity = new Permission();

        entity.RolePermissions.Should().NotBeNull();
        entity.RolePermissions.Should().BeEmpty();
        entity.UserPermissions.Should().NotBeNull();
        entity.UserPermissions.Should().BeEmpty();
        entity.HttpVerb.Should().Be(HttpVerbs.Get);
    }
}
