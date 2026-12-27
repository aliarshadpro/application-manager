using System.Reflection;
using FluentAssertions;
using Xunit;

namespace AliArshadPro.ApplicationManager.AppHost.UnitTests;

public class AppHostSmokeTests
{
    [Fact]
    public void AppHostAssembly_HasEntryPoint()
    {
        var assembly = Assembly.Load("AliArshadPro.ApplicationManager.AppHost");

        assembly.EntryPoint.Should().NotBeNull();
    }

    [Fact]
    public void Program_ContainsCoreResourceNames()
    {
        var repoRoot = FindRepoRoot();
        var programPath = Path.Combine(repoRoot, "AliArshadPro.ApplicationManager.AppHost", "Program.cs");

        File.Exists(programPath).Should().BeTrue();

        var programText = File.ReadAllText(programPath);

        programText.Should().Contain("manager-main-api")
            .And.Contain("manager-api-gateway")
            .And.Contain("manager-migrations")
            .And.Contain("managerdb");
    }

    private static string FindRepoRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);

        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "Directory.Packages.props")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate repository root.");
    }
}
