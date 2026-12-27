using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using AliArshadPro.ApplicationManager.Api.Filters;
using AliArshadPro.ApplicationManager.Api.Middlewares;
using AliArshadPro.ApplicationManager.Api.Options;
using AliArshadPro.ApplicationManager.Api.Services;
using AliArshadPro.ApplicationManager.Api.Transformers;
using AliArshadPro.ApplicationManager.Application;
using AliArshadPro.ApplicationManager.Common;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.EmailIntegration;
using AliArshadPro.ApplicationManager.Identity;
using AliArshadPro.ApplicationManager.Persistence;
using AliArshadPro.ApplicationManager.ServiceDefaults;
using AliArshadPro.ApplicationManager.SmsGatewayIntegration;
using Audit.Core;
using Cortex.Mediator.DependencyInjection;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Validation.AspNetCore;
using Scalar.AspNetCore;
using Serilog;
using static OpenIddict.Abstractions.OpenIddictConstants;
using LogLevel = Audit.Serilog.LogLevel;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

//builder.AddSeqEndpoint(connectionName: "seq");

builder.AddNpgsqlDataSource(connectionName: "managerdb");

var logger = new LoggerConfiguration()
    .WriteTo.OpenTelemetry()
    .ReadFrom.Configuration(builder.Configuration);

Log.Logger = logger.CreateLogger();

Configuration.Setup()
    .UseSerilog(config => config
        .Logger(ev => Log.ForContext(ev.GetType()))
    .LogLevel(ev => (LogLevel)(ev.Environment.Exception != null ?
            Microsoft.Extensions.Logging.LogLevel.Critical
            : Microsoft.Extensions.Logging.LogLevel.Information)));

try
{
    Log.Information($"Environment: {builder.Environment.EnvironmentName}");

    builder.Host.UseSerilog((context, configuration) => configuration.ReadFrom.Configuration(context.Configuration));

    builder.Services.AddHttpContextAccessor();
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        });

    builder.Services.AddCors(options =>
    {
        var allowedOriginsFlat = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();
        var allowedOrigins = allowedOriginsFlat?.Select(x => x.Split(",").Select(s => s.Trim())).SelectMany(x => x).ToArray();
        options.AddPolicy("CorsPolicy", builder =>
        {
            //builder.WithOrigins(allowedOrigins ?? [])
            builder.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
    });


    builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

    // Configure native OpenAPI support (.NET 9+)
    builder.Services.AddOpenApi(options =>
    {
        options.AddDocumentTransformer<BearerSecurityTransformer>();
        options.AddOperationTransformer<TenantIdHeaderTransformer>();
        options.AddSchemaTransformer<GuidSchemaTransformer>();
        options.AddSchemaTransformer<IgnoreDataMemberSchemaTransformer>();
    });

    // Add output caching for OpenAPI document to improve performance
    builder.Services.AddOutputCache(options =>
    {
        options.AddBasePolicy(builder => builder.NoCache());
        options.AddPolicy("OpenApiCache", builder => builder
            .Expire(TimeSpan.FromHours(1))
            .Tag("openapi"));
    });

    builder.Services.Configure<IdentityOptions>(builder.Configuration.GetSection("IdentityOptions"));
    builder.Services.Configure<GatewayOptions>(builder.Configuration.GetSection("Gateway"));
    builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("JwtOptions"));

    builder.Services.AddCortexMediator(
        handlerAssemblyMarkerTypes: [typeof(AliArshadPro.ApplicationManager.Api.Program), typeof(ApplicationModule), typeof(CommonModule)], // assemblies to scan
        configure: options =>
        {
            // Optionally add default behaviors such as Logging
            options
                .AddDefaultBehaviors();
        }
    );

    builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

    // Prevent automatic redirects to /Account/Login for API calls
    builder.Services.ConfigureApplicationCookie(options =>
    {
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

    #region OpenIdDict

    var jwtOptions = builder.Configuration.GetSection("JwtOptions").Get<JwtOptions>()!;
    var signingKey = new SymmetricSecurityKey(
        Convert.FromBase64String(jwtOptions.SigningKey));
    var encryptionKey = new SymmetricSecurityKey(
        Convert.FromBase64String(jwtOptions.EncryptionKey));

    builder.Services.AddOpenIddict()

        // Register the OpenIddict core components.
        .AddCore(options =>
        {
            // Configure OpenIddict to use the Entity Framework Core stores and models.
            // Note: call ReplaceDefaultEntities() to replace the default OpenIddict entities.
            options.UseEntityFrameworkCore()
                .UseDbContext<ApplicationDbContext>();
        })

        // Register the OpenIddict server components.
        .AddServer(options =>
        {
            // Token Validation Expiration
            options.SetAuthorizationCodeLifetime(TimeSpan.FromHours(6)); // Example: 6 hours
            options.SetAccessTokenLifetime(TimeSpan.FromHours(12)); // Example: 12 hours
            options.SetIdentityTokenLifetime(TimeSpan.FromHours(12)); // Example: 12 hours
            options.SetRefreshTokenLifetime(TimeSpan.FromDays(7)); // Example: 7 days


            // Enable the token endpoint.
            options.SetTokenEndpointUris("connect/token");
            options.SetIntrospectionEndpointUris("connect/introspect");
            options.SetAuthorizationEndpointUris("/connect/authorize");

            // Important: Set the issuer to the gateway URL, not the auth server's direct URL
            options.SetIssuer(jwtOptions.Issuer);

            // Enable the password and the refresh token flows.
            options.AllowPasswordFlow()
                .AllowRefreshTokenFlow()
                .AllowClientCredentialsFlow();

            // Accept anonymous clients (i.e clients that don't send a client_id).
            options.AcceptAnonymousClients();

            /// todo: add same certificate for signing and encryption for both API Gateway and Main API
            // Register the signing and encryption credentials.
            // For development, use a consistent signing key
            //if (builder.Environment.IsDevelopment())
            //{
            //    // Use symmetric keys for simplicity in dev
            //    options.AddDevelopmentSigningCertificate().AddSigningKey(signingKey).AddEncryptionKey(encryptionKey);
            //}
            //else
            //{
            //    // Use certificates in production
            //    options.AddDevelopmentSigningCertificate()
            //        .AddDevelopmentEncryptionCertificate();
            //}

            options.AddDevelopmentSigningCertificate()
                .AddSigningKey(signingKey)
                .AddEncryptionKey(encryptionKey);


            // IMPORTANT: Disable HTTPS requirement for local development
            if (builder.Environment.IsDevelopment())
            {
                //options.DisableAccessTokenEncryption(); // Simplify debugging
            }

            // Register the ASP.NET Core host and configure the ASP.NET Core-specific options.
            var useAspNetCore = options.UseAspNetCore()
                .EnableTokenEndpointPassthrough();

            if (builder.Environment.IsDevelopment())
            {
                useAspNetCore.DisableTransportSecurityRequirement();
            }

            //options.RegisterScopes("resource", "openid", "profile");
        })
        // Register the OpenIddict validation components.
        .AddValidation(options =>
        {
            options.AddSigningKey(signingKey);
            options.AddEncryptionKey(encryptionKey);

            // Import the configuration from the local OpenIddict server instance.
            options.UseLocalServer();

            // Register the ASP.NET Core host.
            options.UseAspNetCore();
        });


    #endregion

    // Filters and Extensions
    builder.Services.AddScoped<HeaderFilter>();

    builder.Services.AddCommon(builder.Configuration);
    builder.Services.AddIdentityModule();
    builder.Services.AddPersistence(builder.Configuration, builder.Environment.IsDevelopment());
    builder.Services.AddEmailModule(builder.Configuration);
    builder.Services.AddSmsGatewayModule(builder.Configuration);
    builder.Services.AddApplication();

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme;
    });

    builder.Services.Configure<IdentityOptions>(options =>
    {
        // Configure Identity to use the same JWT claims as OpenIddict instead
        // of the legacy WS-Federation claims it uses by default (ClaimTypes),
        // which saves you from doing the mapping in your authorization controller.
        options.ClaimsIdentity.UserNameClaimType = Claims.Name;
        options.ClaimsIdentity.UserIdClaimType = Claims.Subject;
        options.ClaimsIdentity.RoleClaimType = Claims.Role;
        options.ClaimsIdentity.EmailClaimType = Claims.Email;

        // Note: to require account confirmation before login,
        // register an email sender service (IEmailSender) and
        // set options.SignIn.RequireConfirmedAccount to true.
        //
        // For more information, visit https://aka.ms/aspaccountconf.
        options.SignIn.RequireConfirmedAccount = false;
    });

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("AdminOnly", policy =>
        {
            policy.RequireAuthenticatedUser();
            // Accept either "Admin" or the seeded "Super Role" as admin-level access
            policy.RequireRole("Admin", "Super Role");
        });
    });

    builder.Services.AddHttpClient<IProxyRefreshNotifier, ProxyRefreshNotifier>();

    builder.Services.AddOptions<ServiceProviderOptions>()
        .Configure(options => options.ValidateOnBuild = true);

    var app = builder.Build();

    // Configure the HTTP request pipeline.

    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
        app.UseHttpsRedirection();
    }
    else
    {
        app.UseHsts();
    }

    // Map OpenAPI endpoint and Scalar UI with caching
    app.MapOpenApi();
    //app.MapOpenApi()
    //    .CacheOutput("OpenApiCache");

    app.MapScalarApiReference(options =>
    {
        options.Title = "AliArshadPro.ApplicationManager API";
        options.Theme = ScalarTheme.Purple;
    });

    app.UseCors("CorsPolicy");
    app.UseOutputCache();

    app.UseSerilogRequestLogging();

    // Ensure internal gateway-authenticated principal is established before authZ
    app.UseMiddleware<InternalAuthenticationMiddleware>();

    app.UseAuthentication();
    app.UseAuthorization();

    app.UseMiddleware<ExceptionMiddleware>();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

namespace AliArshadPro.ApplicationManager.Api
{
    public partial class Program { }
}
