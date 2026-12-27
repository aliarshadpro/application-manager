using AliArshadPro.ApplicationManager.Common.Services.Headers;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Common.UnitTests.Services;

public class CommonModuleTests
{
    [Fact]
    public void AddCommon_RegistersHeaderService()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        services.AddCommon(configuration);

        services.Should().Contain(sd => sd.ServiceType == typeof(IHeaderService));
    }
}
