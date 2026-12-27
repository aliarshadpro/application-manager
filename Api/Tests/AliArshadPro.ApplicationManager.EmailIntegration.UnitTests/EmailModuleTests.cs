using FluentAssertions;
using AliArshadPro.ApplicationManager.Common.Models.Settings;
using AliArshadPro.ApplicationManager.EmailIntegration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AliArshadPro.ApplicationManager.EmailIntegration.UnitTests;

public class EmailModuleTests
{
    [Fact]
    public void AddEmailModule_BindsSmtpSettingsFromConfiguration()
    {
        var configValues = new Dictionary<string, string?>
        {
            ["SmtpSettings:From"] = "noreply@example.com",
            ["SmtpSettings:UserName"] = "smtp-user",
            ["SmtpSettings:Password"] = "smtp-pass",
            ["SmtpSettings:Host"] = "smtp.example.com"
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configValues)
            .Build();

        var services = new ServiceCollection();
        services.AddEmailModule(configuration);

        var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<SmtpSettings>>();

        options.Value.From.Should().Be("noreply@example.com");
        options.Value.UserName.Should().Be("smtp-user");
        options.Value.Password.Should().Be("smtp-pass");
        options.Value.Host.Should().Be("smtp.example.com");
    }
}
