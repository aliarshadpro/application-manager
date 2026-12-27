using AliArshadPro.ApplicationManager.Application.CurrentUsers;
using AliArshadPro.ApplicationManager.Common.Interfaces.Authentication;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Identity.Permissions.Handlers;
using AliArshadPro.ApplicationManager.Identity.Permissions.Providers;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Identity.UnitTests;

public class IdentityModuleTests
{
    [Fact]
    public void AddIdentityModule_RegistersExpectedServices()
    {
        var services = new ServiceCollection();
        services.AddHttpContextAccessor();

        services.AddIdentityModule();

        services.Should().Contain(sd => sd.ServiceType == typeof(ITenantService) && sd.ImplementationType == typeof(TenantService));
        services.Should().Contain(sd => sd.ServiceType == typeof(ICurrentUserService) && sd.ImplementationType == typeof(CurrentUserService));
        services.Should().Contain(sd => sd.ServiceType == typeof(ILoggedInUserService) && sd.ImplementationType == typeof(LoggedInUserService));
        services.Should().Contain(sd => sd.ServiceType == typeof(IAuthorizationHandler) && sd.ImplementationType == typeof(PermissionAuthorizationHandler));
        services.Should().Contain(sd => sd.ServiceType == typeof(IAuthorizationPolicyProvider) && sd.ImplementationType == typeof(PermissionPolicyProvider));
    }
}
