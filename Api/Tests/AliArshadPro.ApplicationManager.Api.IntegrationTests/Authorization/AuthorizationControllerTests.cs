using System.Net;
using System.Text.Json;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using AliArshadPro.ApplicationManager.Testing;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AliArshadPro.ApplicationManager.Api.IntegrationTests.Authorization;

public class AuthorizationControllerTests
{
    private static readonly Uri HttpsBaseAddress = new("https://localhost");
    private const string ClientId = "test-client";
    private const string ClientSecret = "test-secret";
    private const string Password = "MyP@ssw0rd!";

    [Fact]
    public async Task Exchange_ClientCredentials_ReturnsAccessToken()
    {
        using var factory = new AuthorizationWebApplicationFactory();
        await EnsureTestClientAsync(factory.Services);

        var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = HttpsBaseAddress
        });
        var response = await client.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = ClientId,
            ["client_secret"] = ClientSecret,
            ["scope"] = "resource"
        }), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        using var doc = JsonDocument.Parse(payload);
        doc.RootElement.GetProperty("access_token").GetString().Should().NotBeNullOrWhiteSpace();
        doc.RootElement.GetProperty("token_type").GetString().Should().Be("Bearer");
    }

    [Fact]
    public async Task Exchange_PasswordGrant_ReturnsAccessToken()
    {
        using var factory = new AuthorizationWebApplicationFactory();
        await EnsureTestClientAsync(factory.Services);
        var userName = $"user-{Guid.NewGuid():N}";
        var email = $"{userName}@example.com";

        await EnsureTestUserAsync(factory.Services, userName, email);

        var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = HttpsBaseAddress
        });
        var response = await client.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["client_id"] = ClientId,
            ["client_secret"] = ClientSecret,
            ["username"] = userName,
            ["password"] = Password,
            ["scope"] = "resource"
        }), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        using var doc = JsonDocument.Parse(payload);
        doc.RootElement.GetProperty("access_token").GetString().Should().NotBeNullOrWhiteSpace();
        doc.RootElement.GetProperty("token_type").GetString().Should().Be("Bearer");
    }

    [Fact]
    public async Task Exchange_PasswordGrant_InvalidPassword_ReturnsInvalidGrant()
    {
        using var factory = new AuthorizationWebApplicationFactory();
        await EnsureTestClientAsync(factory.Services);
        var userName = $"user-{Guid.NewGuid():N}";
        var email = $"{userName}@example.com";

        await EnsureTestUserAsync(factory.Services, userName, email);

        var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = HttpsBaseAddress
        });
        var response = await client.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["client_id"] = ClientId,
            ["client_secret"] = ClientSecret,
            ["username"] = userName,
            ["password"] = "wrong-password",
            ["scope"] = "resource"
        }), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var payload = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        using var doc = JsonDocument.Parse(payload);
        doc.RootElement.GetProperty("error").GetString().Should().Be(Errors.InvalidGrant);
    }

    private static async Task EnsureTestClientAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();
        if (await manager.FindByClientIdAsync(ClientId) is not null)
        {
            return;
        }

        var descriptor = new OpenIddictApplicationDescriptor
        {
            ClientId = ClientId,
            ClientSecret = ClientSecret,
            DisplayName = "Integration Test Client",
            Permissions =
            {
                OpenIddictConstants.Permissions.Endpoints.Token,
                OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
                OpenIddictConstants.Permissions.GrantTypes.Password,
                OpenIddictConstants.Permissions.GrantTypes.RefreshToken,
                OpenIddictConstants.Permissions.Scopes.Email,
                OpenIddictConstants.Permissions.Scopes.Profile,
                OpenIddictConstants.Permissions.Scopes.Roles,
                OpenIddictConstants.Permissions.Prefixes.Scope + "resource"
            }
        };

        await manager.CreateAsync(descriptor);
    }

    private static async Task EnsureTestUserAsync(IServiceProvider services, string userName, string email)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var tenantId = Guid.NewGuid();
        db.Tenants.Add(new Tenant { Id = tenantId, OrganizationName = $"tenant-{tenantId:N}", Url = "https://example.com" });
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);

        var user = new ApplicationUser
        {
            UserName = userName,
            Email = email,
            DisplayName = "Test User",
            EmailConfirmed = true,
            TenantId = tenantId
        };

        var result = await userManager.CreateAsync(user, Password);
        result.Succeeded.Should().BeTrue();
    }

    private sealed class AuthorizationWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly SqliteInMemoryDatabase _database = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            Environment.SetEnvironmentVariable(
                "ConnectionStrings__managerdb",
                "Host=localhost;Port=5432;Database=test;Username=test;Password=test");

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
}
