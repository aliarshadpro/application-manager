using AliArshadPro.ApplicationManager.Application.Mappings;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Extensions;

public class ApplicationModuleTests
{
    [Fact]
    public void AddApplication_RegistersMappers()
    {
        var services = new ServiceCollection();

        services.AddApplication();
        var provider = services.BuildServiceProvider();

        provider.GetRequiredService<ApplicationMapper>().Should().NotBeNull();
        provider.GetRequiredService<RoleMapper>().Should().NotBeNull();
        provider.GetRequiredService<PermissionMapper>().Should().NotBeNull();
        provider.GetRequiredService<ServiceMapper>().Should().NotBeNull();
        provider.GetRequiredService<ClusterMapper>().Should().NotBeNull();
        provider.GetRequiredService<UserMapper>().Should().NotBeNull();
        provider.GetRequiredService<TenantMapper>().Should().NotBeNull();
        provider.GetRequiredService<Application.Mappings.SubscriptionPlanMapper>().Should().NotBeNull();
        provider.GetRequiredService<TenantSubscriptionMapper>().Should().NotBeNull();
    }
}
