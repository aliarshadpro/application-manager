using AliArshadPro.ApplicationManager.Identity.Permissions.Requirements;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Identity.UnitTests.Permissions;

public class PermissionRequirementTests
{
    [Fact]
    public void Constructor_SetsPermission()
    {
        var requirement = new PermissionRequirement("Permissions.Users.Read");

        requirement.Permission.Should().Be("Permissions.Users.Read");
    }
}
