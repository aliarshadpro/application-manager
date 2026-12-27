using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Identity.UnitTests.Permissions;

public class PermissionRulesTests
{
    [Fact]
    public void Rules_ContainsKnownPermissions()
    {
        PermissionRules.Rules.Should().ContainKey("ApplicationUserPermissions.List");
        PermissionRules.Rules.Should().ContainKey("ApplicationRolePermissions.Create");
        PermissionRules.Rules.Should().ContainKey("ApplicationLookupPermissions.Tenants");
    }

    [Fact]
    public void Rules_MappingValues_AreNotEmpty()
    {
        PermissionRules.Rules.Values.Should().NotContain(string.Empty);
    }
}
