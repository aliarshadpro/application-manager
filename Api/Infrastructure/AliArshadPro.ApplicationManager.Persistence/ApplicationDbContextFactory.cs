using Microsoft.EntityFrameworkCore.Design;

namespace AliArshadPro.ApplicationManager.Persistence;

/// <summary>
/// Don't delete this file as it is the part of the migration process.
/// If you delete it, you will lose the ability to create migrations.
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        // Same variable the services read (ConnectionStrings:managerdb). Commands that don't connect, such as
        // "migrations add", work with the password-less fallback; "database update" needs the variable set.
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__managerdb")
                               ?? "Host=localhost;Database=managerdb;Username=postgres";
        optionsBuilder.UseNpgsql(connectionString);

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}