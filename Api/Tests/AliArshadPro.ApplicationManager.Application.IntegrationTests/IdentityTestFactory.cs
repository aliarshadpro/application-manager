using AliArshadPro.ApplicationManager.Common.Interfaces.Authentication;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Application.IntegrationTests;

public static class IdentityTestFactory
{
    public static IdentityTestContext Create(SqliteConnection connection, Guid currentUserId)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<ICurrentUserService>(new TestCurrentUserService(currentUserId));

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(connection).EnableSensitiveDataLogging());

        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
            })
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();

        return new IdentityTestContext(
            provider,
            context,
            provider.GetRequiredService<UserManager<ApplicationUser>>(),
            provider.GetRequiredService<RoleManager<ApplicationRole>>());
    }

    public sealed record IdentityTestContext(
        ServiceProvider Provider,
        ApplicationDbContext Context,
        UserManager<ApplicationUser> UserManager,
        RoleManager<ApplicationRole> RoleManager)
        : IDisposable
    {
        public void Dispose()
        {
            Context.Dispose();
            Provider.Dispose();
        }
    }

    private sealed class TestCurrentUserService(Guid userId) : ICurrentUserService
    {
        public Guid UserId { get; } = userId;
        public bool IsAuthenticated => true;
    }
}
