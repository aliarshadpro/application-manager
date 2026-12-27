using FluentAssertions;
using AliArshadPro.ApplicationManager.ServiceDefaults;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;

namespace AliArshadPro.ApplicationManager.ServiceDefaults.UnitTests;

public class ServiceDefaultsTests
{
    [Fact]
    public async Task AddDefaultHealthChecks_RegistersSelfCheck()
    {
        var builder = Host.CreateApplicationBuilder();

        builder.AddDefaultHealthChecks();

        using var provider = builder.Services.BuildServiceProvider();
        var service = provider.GetRequiredService<HealthCheckService>();
        var report = await service.CheckHealthAsync(registration => registration.Name == "self");

        report.Entries.Should().ContainKey("self");
        report.Entries["self"].Status.Should().Be(HealthStatus.Healthy);
    }

    [Fact]
    public void AddServiceDefaults_RegistersHealthCheckService()
    {
        var builder = Host.CreateApplicationBuilder();

        builder.AddServiceDefaults();

        var provider = builder.Services.BuildServiceProvider();

        provider.GetService<HealthCheckService>().Should().NotBeNull();
    }
}
