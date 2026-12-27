using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Identity;
using AliArshadPro.ApplicationManager.MigrationService;
using AliArshadPro.ApplicationManager.Persistence;
using AliArshadPro.ApplicationManager.ServiceDefaults;
using Microsoft.AspNetCore.Identity;
using AliArshadPro.ApplicationManager.Persistence;
using OpenIddict.Abstractions;

try
{

    var builder = Host.CreateApplicationBuilder(args);

    builder.AddServiceDefaults();

    builder.Services.AddHttpContextAccessor();

    builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

    builder.Services.AddIdentityModule();

    builder.Services.AddHostedService<Worker>();

    builder.Services.AddOpenTelemetry()
        .WithTracing(tracing => tracing.AddSource(Worker.ActivitySourceName));

    builder.AddNpgsqlDataSource("managerdb");

    builder.AddNpgsqlDbContext<ApplicationDbContext>("managerdb");

    builder.Services.AddOpenIddict()
        // Register the OpenIddict core components.
        .AddCore(options =>
        {
            // Configure OpenIddict to use the Entity Framework Core stores and models.
            // Note: call ReplaceDefaultEntities() to replace the default entities.
            options.UseEntityFrameworkCore()
                .UseDbContext<ApplicationDbContext>();
        })

        // Register the OpenIddict server components.
        .AddServer(options =>
        {
            // Enable the token endpoint.
            options.SetTokenEndpointUris("connect/token");

            // Enable the client credentials flow.
            options
                .AllowClientCredentialsFlow()
                .AllowPasswordFlow()
                .AllowRefreshTokenFlow();

            // Register the signing and encryption credentials.
            if (builder.Environment.IsDevelopment())
            {
                options.AddDevelopmentEncryptionCertificate()
                    .AddDevelopmentSigningCertificate();
            }
            else
            {
                options.AddEphemeralEncryptionKey()
                    .AddEphemeralSigningKey();
            }

            // Register the ASP.NET Core host and configure the ASP.NET Core options.
            options.UseAspNetCore()
                .DisableTransportSecurityRequirement()
                .EnableTokenEndpointPassthrough();

            options.RegisterScopes(OpenIddictConstants.Permissions.Scopes.Email,
                OpenIddictConstants.Permissions.Scopes.Profile,
                OpenIddictConstants.Permissions.Scopes.Roles,
                OpenIddictConstants.Permissions.Prefixes.Scope + "manager-api");
        })

        // Register the OpenIddict validation components.
        .AddValidation(options =>
        {
            // Import the configuration from the local OpenIddict server instance.
            options.UseLocalServer();

            // Register the ASP.NET Core host.
            options.UseAspNetCore();
        });


    builder.Services.AddOptions<ServiceProviderOptions>()
        .Configure(options => options.ValidateOnBuild = true);

    var host = builder.Build();
    host.Run();

}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
    throw;
}