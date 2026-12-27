using FluentAssertions;
using AliArshadPro.ApplicationManager.Common.Models.Settings;
using AliArshadPro.ApplicationManager.SmsGatewayIntegration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AliArshadPro.ApplicationManager.SmsGatewayIntegration.UnitTests;

public class SmsGatewayModuleTests
{
    [Fact]
    public void AddSmsGatewayModule_BindsSettingsFromConfiguration()
    {
        var configValues = new Dictionary<string, string?>
        {
            ["SmsGatewaySettings:UserName"] = "sms-user",
            ["SmsGatewaySettings:Password"] = "sms-pass",
            ["SmsGatewaySettings:Header"] = "SmsHeader"
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configValues)
            .Build();

        var services = new ServiceCollection();
        services.AddSmsGatewayModule(configuration);

        var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<SmsGatewaySettings>>();

        options.Value.UserName.Should().Be("sms-user");
        options.Value.Password.Should().Be("sms-pass");
        options.Value.Header.Should().Be("SmsHeader");
    }
}
