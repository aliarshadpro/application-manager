using System.Diagnostics;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Identity;
using AliArshadPro.ApplicationManager.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenIddict.Abstractions;

namespace AliArshadPro.ApplicationManager.MigrationService;

public class Worker(
    ILogger<Worker> logger,
    IServiceProvider serviceProvider,
    IHostApplicationLifetime hostApplicationLifetime) : BackgroundService
{
    public const string ActivitySourceName = "Migrations";
    private static readonly ActivitySource s_activitySource = new(ActivitySourceName);

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        using var activity = s_activitySource.StartActivity("Migrating Database", ActivityKind.Client);

        try
        {
            using var scope = serviceProvider.CreateScope();
            await using var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            using var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            using var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
            var applicationManager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            await RunMigrationAsync(dbContext, cancellationToken);
            await SeedClients(dbContext, applicationManager, configuration, cancellationToken);
            var tenant = await SeedTenants(dbContext, cancellationToken);
            var application = await SeedApplications(dbContext, cancellationToken);
            var service = await SeedServices(application, dbContext, configuration, cancellationToken);
            await SeedPermissions(service, dbContext, cancellationToken);
            await SeedRoles(tenant, dbContext, roleManager, cancellationToken);
            await SeedUsers(tenant, dbContext, userManager, configuration, cancellationToken);
        }
        catch (Exception ex)
        {
            activity?.AddException(ex);
            logger.LogError(ex, "An error occurred while migrating or initializing the database.");
            throw;
        }

        hostApplicationLifetime.StopApplication();
    }

    private static async Task RunMigrationAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken)
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            // Run migration in a transaction to avoid partial migration if it fails.
            await dbContext.Database.MigrateAsync(cancellationToken);
        });
    }

    private static async Task SeedClients(ApplicationDbContext context,
        IOpenIddictApplicationManager applicationManager, IConfiguration configuration, CancellationToken cancellationToken)
    {
        if (await applicationManager.FindByClientIdAsync("manager-web", cancellationToken) is null)
        {
            var strategy = context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                await applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
                {
                    ClientId = "manager-web",
                    ClientSecret = configuration["SeedClient:ClientSecret"] is { Length: > 0 } clientSecret
                        ? clientSecret
                        : throw new InvalidOperationException("SeedClient:ClientSecret is not configured."),
                    DisplayName = "Application Manager Frontend",
                    ApplicationType = "web",
                    Permissions =
                    {
                        OpenIddictConstants.Permissions.Endpoints.Token,
                        OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
                        OpenIddictConstants.Permissions.GrantTypes.Password,
                        OpenIddictConstants.Permissions.GrantTypes.RefreshToken,
                        OpenIddictConstants.Permissions.Scopes.Email,
                        OpenIddictConstants.Permissions.Scopes.Profile,
                        OpenIddictConstants.Permissions.Scopes.Roles,
                        OpenIddictConstants.Permissions.Prefixes.Scope + "manager-api"
                    }
                }, cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            });
        }
    }

    private static async Task<Tenant> SeedTenants(ApplicationDbContext context, CancellationToken cancellationToken)
    {
        var tenant = await context.Tenants.SingleOrDefaultAsync(
            x => x.OrganizationName.ToLower().Equals("default".ToLower()),
            cancellationToken);

        if (tenant is null)
        {
            tenant = new Tenant
            {
                OrganizationName = "default",
                Url = "https://default.example.com",
                Configurations = new Dictionary<object, object>
                {
                }
            };
            var strategy = context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                await context.Tenants.AddAsync(tenant, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            });
        }

        return tenant;
    }

    private static async Task<Domain.Entities.Application> SeedApplications(ApplicationDbContext context,
        CancellationToken cancellationToken)
    {
        var application =
            await context.Applications.SingleOrDefaultAsync(x => x.Title.ToLower().Equals("manager".ToLower()),
                cancellationToken);
        if (application is null)
        {
            var strategy = context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                application = new Domain.Entities.Application { Title = "manager" };
                await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                await context.Applications.AddAsync(application,
                    cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            });
        }

        return application!;
    }

    private static async Task<Service> SeedServices(Domain.Entities.Application application,
        ApplicationDbContext context, IConfiguration configuration, CancellationToken cancellationToken)
    {
        var service = await context.Services.SingleOrDefaultAsync(x => x.Title.ToLower().Equals("manager".ToLower()),
            cancellationToken);
        if (service is null)
        {
            var strategy = context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                service = new Service { Title = "manager", ApplicationId = application.Id };
                await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                await context.Services.AddAsync(service, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            });
        }

        await SeedServiceProxyArtifacts(service!, context, configuration, cancellationToken);

        return service!;
    }

    private static async Task SeedServiceProxyArtifacts(Service service, ApplicationDbContext context, IConfiguration configuration, CancellationToken cancellationToken)
    {
        var destinationAddress = configuration.GetValue<string>("services:manager-main-api:https:0") ?? "http://manager-main-api:8080";
        const string clusterName = "manager";
        const string swaggerPrefix = "/manager";
        const string swaggerMetadataPath = "/openapi/v1.json";

        var cluster = await context.Clusters
            .SingleOrDefaultAsync(c => c.Name.ToLower() == clusterName.ToLower(), cancellationToken);

        if (cluster is null)
        {
            var strategy = context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                cluster = new Cluster
                {
                    Name = clusterName,
                    DestinationAddress = destinationAddress,
                    SwaggerPrefixPath = swaggerPrefix,
                    SwaggerMetadataPath = swaggerMetadataPath,
                    ExposeSwagger = true
                };
                await context.Clusters.AddAsync(cluster, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            });
        }
        else
        {
            var updated = false;

            if (!string.Equals(cluster.DestinationAddress, destinationAddress, StringComparison.OrdinalIgnoreCase))
            {
                cluster.DestinationAddress = destinationAddress;
                updated = true;
            }

            if (string.IsNullOrWhiteSpace(cluster.SwaggerPrefixPath))
            {
                cluster.SwaggerPrefixPath = swaggerPrefix;
                updated = true;
            }

            if (string.IsNullOrWhiteSpace(cluster.SwaggerMetadataPath))
            {
                cluster.SwaggerMetadataPath = swaggerMetadataPath;
                updated = true;
            }

            if (!cluster.ExposeSwagger)
            {
                cluster.ExposeSwagger = true;
                updated = true;
            }

            if (updated)
            {
                context.Clusters.Update(cluster);
                await context.SaveChangesAsync(cancellationToken);
            }
        }

        var routeKey = "manager-default";
        const string matchPath = "/manager/{**catch-all}";

        var route = await context.Routes.SingleOrDefaultAsync(r => r.RouteKey == routeKey, cancellationToken);

        if (route is null)
        {
            var strategy = context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                route = new Route
                {
                    RouteKey = routeKey,
                    MatchPath = matchPath,
                    ClusterId = cluster!.Id,
                    Order = 0,
                    IsPublished = true
                };
                await context.Routes.AddAsync(route, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            });
        }
        else
        {
            var changed = false;

            if (!string.Equals(route.MatchPath, matchPath, StringComparison.Ordinal))
            {
                route.MatchPath = matchPath;
                changed = true;
            }

            if (route.ClusterId != cluster!.Id)
            {
                route.ClusterId = cluster.Id;
                changed = true;
            }

            if (route.Order != 0)
            {
                route.Order = 0;
                changed = true;
            }

            if (!route.IsPublished)
            {
                route.IsPublished = true;
                changed = true;
            }

            if (!string.IsNullOrWhiteSpace(route.PathPrefixToRemove))
            {
                route.PathPrefixToRemove = null;
                changed = true;
            }

            if (!string.IsNullOrWhiteSpace(route.AllowedMethods))
            {
                route.AllowedMethods = null;
                changed = true;
            }

            if (changed)
            {
                context.Routes.Update(route);
                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }

    private static async Task SeedPermissions(Service service, ApplicationDbContext context,
        CancellationToken cancellationToken)
    {
        var permissionRules = PermissionRules.Rules;
        foreach (var permissionRule in permissionRules)
        {
            var permission = await context.Permissions
                .SingleOrDefaultAsync(x => x.ServiceId == service.Id && x.Name == permissionRule.Key,
                    cancellationToken);

            if (permission is not null) continue;

            var strategy = context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                permission = new Permission
                {
                    ServiceId = service.Id,
                    Name = permissionRule.Key,
                    Value = permissionRule.Value,
                    ApiEndpoint = "",
                    HttpVerb = HttpVerbs.Unknown
                };
                await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                await context.Permissions.AddAsync(permission, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            });
        }
    }

    private static async Task SeedRoles(Tenant tenant, ApplicationDbContext context, RoleManager<ApplicationRole> roleManager,
        CancellationToken cancellationToken)
    {
        const string roleName = "Super Role";
        if (await roleManager.FindByNameAsync(roleName) is null)
        {
            var permissions = await context.Permissions.ToListAsync(cancellationToken);
            var strategy = context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                var role = new ApplicationRole
                {
                    Name = roleName,
                    Permissions = permissions,
                    TenantId = tenant.Id,
                    IsActive = true
                };
                var result = await roleManager.CreateAsync(role);
                if (!result.Succeeded)
                {
                    throw new Exception(string.Join(Environment.NewLine, result.Errors.Select(e => e.Description)));
                }

                await transaction.CommitAsync(cancellationToken);
            });
        }
    }

    private static async Task SeedUsers(Tenant tenant, ApplicationDbContext context, UserManager<ApplicationUser> userManager,
        IConfiguration configuration, CancellationToken cancellationToken)
    {
        if (!await context.Users.AnyAsync(x => x.UserName == "admin", cancellationToken: cancellationToken))
        {
            var password = configuration["SeedAdmin:Password"] is { Length: > 0 } configuredPassword
                ? configuredPassword
                : throw new InvalidOperationException("SeedAdmin:Password is not configured.");

            var strategy = context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                var user = new ApplicationUser
                {
                    Email = "admin@example.com",
                    UserName = "admin",
                    DisplayName = "Super Admin",
                    EmailConfirmed = true,
                    TenantId = tenant.Id,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    result = await userManager.AddToRoleAsync(user, "Super Role");
                }
                if (!result.Succeeded)
                {
                    throw new Exception(string.Join(Environment.NewLine, result.Errors.Select(e => e.Description)));
                }

                await transaction.CommitAsync(cancellationToken);
            });
        }
    }
}



