using AliArshadPro.ApplicationManager.Api.Services;
using AliArshadPro.ApplicationManager.Persistence;
using AliArshadPro.ApplicationManager.Testing;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AliArshadPro.ApplicationManager.Api.IntegrationTests;

public sealed class ApiWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteInMemoryDatabase _database = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Program reads these before Build(), where ConfigureAppConfiguration values are not visible yet
        foreach (var (key, value) in TestConfiguration.CreateInMemorySettings())
            Environment.SetEnvironmentVariable(key.Replace(":", "__"), value);

        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(TestConfiguration.CreateInMemorySettings());
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<ApplicationDbContext>();
            services.RemoveAll(typeof(DbContextOptions<ApplicationDbContext>));
            services.RemoveAll(typeof(DbContextOptions));
            services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();

            var npgsqlDescriptors = services
                .Where(descriptor =>
                {
                    var implType = descriptor.ImplementationType;
                    var instanceType = descriptor.ImplementationInstance?.GetType();
                    var factoryType = descriptor.ImplementationFactory?.Method?.DeclaringType;
                    var implAsm = implType?.Assembly.GetName().Name;
                    var svcAsm = descriptor.ServiceType.Assembly.GetName().Name;
                    var implFullName = implType?.FullName;
                    var svcFullName = descriptor.ServiceType.FullName;
                    var instanceFullName = instanceType?.FullName;
                    var factoryFullName = factoryType?.FullName;

                    return (implAsm?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) ?? false)
                        || (svcAsm?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) ?? false)
                        || (implFullName?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) ?? false)
                        || (svcFullName?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) ?? false)
                        || (instanceFullName?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) ?? false)
                        || (factoryFullName?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) ?? false)
                        || (implFullName?.Contains("Postgre", StringComparison.OrdinalIgnoreCase) ?? false)
                        || (svcFullName?.Contains("Postgre", StringComparison.OrdinalIgnoreCase) ?? false)
                        || (instanceFullName?.Contains("Postgre", StringComparison.OrdinalIgnoreCase) ?? false)
                        || (factoryFullName?.Contains("Postgre", StringComparison.OrdinalIgnoreCase) ?? false);
                })
                .ToList();

            foreach (var descriptor in npgsqlDescriptors)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(_database.Connection));

            services.RemoveAll<IProxyRefreshNotifier>();
            services.AddSingleton<TestProxyRefreshNotifier>();
            services.AddSingleton<IProxyRefreshNotifier>(sp => sp.GetRequiredService<TestProxyRefreshNotifier>());

            services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = "Test";
                    options.DefaultChallengeScheme = "Test";
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                    "Test", _ => { });

            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Database.EnsureCreated();
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _database.Dispose();
        }

        base.Dispose(disposing);
    }
}
