using AliArshadPro.ApplicationManager.Common.Interfaces.Authentication;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Application.UnitTests;

public static class TestIdentityFactory
{
    public static IdentityTestContext Create()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection();
        services.AddSingleton<ICurrentUserService>(new TestCurrentUserService());
        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connection));
        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        var provider = services.BuildServiceProvider();
        var scope = provider.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

        return new IdentityTestContext(connection, scope, context, userManager, roleManager);
    }

    public sealed class IdentityTestContext : IDisposable
    {
        public IdentityTestContext(
            SqliteConnection connection,
            IServiceScope scope,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager)
        {
            Connection = connection;
            Scope = scope;
            Context = context;
            UserManager = userManager;
            RoleManager = roleManager;
        }

        public SqliteConnection Connection { get; }
        public IServiceScope Scope { get; }
        public ApplicationDbContext Context { get; }
        public UserManager<ApplicationUser> UserManager { get; }
        public RoleManager<ApplicationRole> RoleManager { get; }

        public void Dispose()
        {
            Scope.Dispose();
            Connection.Dispose();
        }
    }

    private sealed class TestCurrentUserService : ICurrentUserService
    {
        public Guid UserId { get; } = Guid.NewGuid();
        public bool IsAuthenticated => true;
    }
}
