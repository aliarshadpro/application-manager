using System.Reflection;
using FluentAssertions;
using Xunit;

namespace AliArshadPro.ApplicationManager.MigrationService.SmokeTests;

public class MigrationServiceSmokeTests
{
    [Fact]
    public void MigrationServiceAssembly_HasEntryPoint()
    {
        var assembly = Assembly.Load("AliArshadPro.ApplicationManager.MigrationService");

        assembly.EntryPoint.Should().NotBeNull();
    }

    [Fact]
    public void Program_ConfiguresManagerDb()
    {
        var repoRoot = FindRepoRoot();
        var programPath = Path.Combine(repoRoot, "Api", "Workers", "AliArshadPro.ApplicationManager.MigrationService", "Program.cs");

        File.Exists(programPath).Should().BeTrue();

        var programText = File.ReadAllText(programPath);

        programText.Should().Contain("AddNpgsqlDataSource(\"managerdb\")")
            .And.Contain("AddNpgsqlDbContext<ApplicationDbContext>(\"managerdb\")")
            .And.Contain("AddHostedService<Worker>()");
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
