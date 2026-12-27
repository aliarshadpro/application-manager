using AliArshadPro.ApplicationManager.Common.Interfaces.Authentication;
using AliArshadPro.ApplicationManager.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Application.IntegrationTests;

public static class TestDbContextFactory
{
    public static ApplicationDbContext Create(SqliteConnection connection, Guid? userId = null)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .EnableSensitiveDataLogging()
            .Options;

        var services = new ServiceCollection()
            .AddSingleton<ICurrentUserService>(new TestCurrentUserService(userId ?? Guid.NewGuid()))
            .BuildServiceProvider();

        var context = new ApplicationDbContext(options, services);
        context.Database.EnsureCreated();
        return context;
    }

    private sealed class TestCurrentUserService(Guid userId) : ICurrentUserService
    {
        public Guid UserId { get; } = userId;
        public bool IsAuthenticated => true;
    }
}
