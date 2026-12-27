using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;
using EntityFramework.Exceptions.PostgreSQL;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Persistence;

public static class PersistenceModule
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration, bool isDevelopment)
    {
        services.AddDbContextPool<ApplicationDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("managerdb")
                                   ?? throw new InvalidOperationException("Connection string 'database' not found.");

            if (isDevelopment)
            {
                connectionString = $"{connectionString};Include Error Detail=true;";
            }

            options.UseNpgsql(connectionString,
                               b =>
                               {
                                   b.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                                   b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                                   b.EnableRetryOnFailure(3, TimeSpan.FromSeconds(10), null);
                               });

            options.UseOpenIddict();
            options.UseExceptionProcessor();
        });

        services.AddScoped<ITransactionService>(provider => provider.GetService<ApplicationDbContext>()!);

        return services;
    }
}