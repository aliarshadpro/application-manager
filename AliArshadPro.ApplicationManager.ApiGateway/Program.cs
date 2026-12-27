using System.Security.Claims;
using AliArshadPro.ApplicationManager.ApiGateway.Configs;
using AliArshadPro.ApplicationManager.ApiGateway.Middlewares;
using AliArshadPro.ApplicationManager.ApiGateway.Providers;
using AliArshadPro.ApplicationManager.ApiGateway.Services;
using AliArshadPro.ApplicationManager.ApiGateway.Transformations;
using AliArshadPro.ApplicationManager.ApiGateway.Transformers;
using AliArshadPro.ApplicationManager.ApiGateway.Utilities;
using AliArshadPro.ApplicationManager.Common.Configs;
using AliArshadPro.ApplicationManager.Common.Helpers;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Identity;
using AliArshadPro.ApplicationManager.Persistence;
using AliArshadPro.ApplicationManager.ServiceDefaults;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;
using Yarp.ReverseProxy.Transforms;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();


var logger = new LoggerConfiguration()
    .WriteTo.OpenTelemetry()
    .ReadFrom.Configuration(builder.Configuration);

Log.Logger = logger.CreateLogger();

// Add services to the container.
try
{
    Log.Information($"Environment: {builder.Environment.EnvironmentName}");

    var isOpenApiGeneration = OpenApiGenerationDetector.IsGenerating();
    if (isOpenApiGeneration && string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("managerdb")))
    {
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:managerdb"] = "Host=localhost;Database=managerdb;Username=postgres;Password=postgres"
        });
    }

    var servicesManagerMainApiHttps = builder.Configuration.GetValue<string>("services:manager-main-api:https:0");
    Log.Information("AliArshadPro.ApplicationManager Main API URL: {ServicesManagerMainApiHttps}", servicesManagerMainApiHttps);

    // Configure native OpenAPI with aggregation from backend services
    builder.Services.AddOpenApi("v1", options =>
    {
        options.AddDocumentTransformer<AggregatedDocumentTransformer>();
    });

    // Register OpenAPI aggregation services
    builder.Services.AddHttpClient();
    builder.Services.AddSingleton<IOpenApiDocumentFetcher, OpenApiDocumentFetcher>();
    builder.Services.AddSingleton<IOpenApiDocumentMerger, OpenApiDocumentMerger>();
    builder.Services.AddSingleton<IOpenApiAggregationService, OpenApiAggregationService>();

    builder.Services.AddControllers();

    builder.Services.AddHttpContextAccessor();

    if (!builder.Environment.IsEnvironment("Testing"))
    {
        builder.AddNpgsqlDataSource("managerdb");
        builder.AddNpgsqlDbContext<ApplicationDbContext>("managerdb");
    }

    builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

    // Prevent cookie auth from redirecting APIs to /Account/Login (use status codes instead)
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

    builder.Services.AddIdentityModule();

    builder.Services.AddMemoryCache();

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("AdminOnly", policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireRole("Admin");
        });
    });

    // Register Permission Service
    builder.Services.AddScoped<IPermissionService, PermissionService>();

    // Configure Permission Verification Middleware
    builder.Services.Configure<PermissionVerificationConfig>(
        builder.Configuration.GetSection(PermissionVerificationConfig.SectionName));

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("CorsPolicy", builder =>
        {
            builder.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
    });

    // Add authentication but don't require it globally
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            var identityConfig = builder.Configuration.GetSection("Identity").Get<IdentityConfig>()!;
            options.Authority = identityConfig.Authority; // Your auth server URL
            options.Audience = "resource";
            options.RequireHttpsMetadata = identityConfig.RequireHttpsMetadata; // Only for development

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ClockSkew = TimeSpan.FromMinutes(5),

                IssuerSigningKey = new SymmetricSecurityKey(
                    Convert.FromBase64String(identityConfig.SigningKey)),

                TokenDecryptionKey = new SymmetricSecurityKey(Convert.FromBase64String(identityConfig.EncryptionKey)),

                // Add these for debugging
                ValidIssuer = identityConfig.Issuer, // Should match your auth server
                ValidAudience = "resource"
            };

            if (builder.Environment.IsDevelopment())
            {
                // Add event handlers for debugging
                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        Log.Error(context.Exception, "JWT Authentication failed: {Error}", context.Exception.Message);
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = context =>
                    {
                        Log.Information("JWT Token validated successfully for user: {User}",
                            context.Principal?.Identity?.Name ?? "Unknown");

                        foreach (var claim in context.Principal?.Claims ?? Enumerable.Empty<Claim>())
                        {
                            Log.Information("Validated Claim - {Type}: {Value}", claim.Type, claim.Value);
                        }

                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        Log.Warning("JWT Challenge triggered: {Error}, {ErrorDescription}",
                            context.Error, context.ErrorDescription);
                        return Task.CompletedTask;
                    }
                };
            }
        });

    builder.Services.AddRateLimiter(rateLimiterOptions =>
    {
        rateLimiterOptions.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        rateLimiterOptions.AddFixedWindowLimiter("fixed", options =>
        {
            options.Window = TimeSpan.FromSeconds(10);
            options.PermitLimit = 5;
        });
    });

    // Register dynamic in-memory YARP provider and seed from config
    var dynamicProvider = new DynamicProxyConfigProvider();
    dynamicProvider.Update([], []);
    builder.Services.AddSingleton(dynamicProvider);
    builder.Services.AddSingleton<IDynamicProxyConfigUpdater>(dynamicProvider);
    builder.Services.AddSingleton<IProxyConfigProvider>(dynamicProvider);
    builder.Services.AddSingleton<IProxyConfigSynchronizer, DatabaseProxyConfigSynchronizer>();

    // Add YARP with transforms
    builder.Services
        .AddReverseProxy()
        .AddTransforms(builderContext => builderContext.AddRequestTransform(transformContext =>
        {
            transformContext.ProxyRequest.Headers.Remove("Authorization");
            return ValueTask.CompletedTask;
        }))
        .AddTransformFactory<HeaderTransformFactory>();

    builder.Services.AddOptions<ServiceProviderOptions>()
        .Configure(options => options.ValidateOnBuild = true);

    // Proxy refresh is push-based from AliArshadPro.ApplicationManager.API after writes

    var app = builder.Build();

    if (!isOpenApiGeneration)
    {
        using var scope = app.Services.CreateScope();
        var synchronizer = scope.ServiceProvider.GetRequiredService<IProxyConfigSynchronizer>();
        await synchronizer.RefreshAsync();
    }

    // Proxy configuration is loaded from the database at startup

    app.UseCors();

    app.MapDefaultEndpoints();

    app.UseHttpsRedirection();

    app.UseRouting();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    // Map OpenAPI endpoint and Scalar UI for Gateway's own endpoints
    app.MapOpenApi();

    app.MapScalarApiReference(options =>
    {
        options.Title = "AliArshadPro.ApplicationManager API Gateway";
        options.Theme = ScalarTheme.Purple;
    });

    if (app.Environment.IsEnvironment("Testing"))
    {
        app.MapGet("/__test/headers", (HttpContext httpContext) =>
        {
            var headers = httpContext.Request.Headers
                .ToDictionary(header => header.Key, header => header.Value.ToString());
            return Results.Json(headers);
        });
    }

    app.MapPost("/api/v1/proxy/refresh", async (HttpContext httpContext, IConfiguration configuration, IProxyConfigSynchronizer synchronizer, CancellationToken cancellationToken) =>
    {
        // Authenticated callers must be Admin. The internal signature only counts for anonymous callers (the API),
        // because TokenToHeaderMiddleware signs every authenticated request with the same secret.
        var user = httpContext.User;
        bool IsSignatureValid()
        {
            var secret = configuration["Internal:SignatureSecret"] is { Length: > 0 } configuredSecret
                ? configuredSecret
                : throw new InvalidOperationException("Internal:SignatureSecret is not configured.");
            var headers = httpContext.Request.Headers;
            return GatewayIdentitySignature.IsValid(
                secret,
                headers[GatewayIdentitySignature.TimestampHeader].FirstOrDefault(),
                headers[GatewayIdentitySignature.SignatureHeader].FirstOrDefault(),
                h => headers[h].ToString(),
                DateTimeOffset.UtcNow);
        }

        var allowed = user.Identity?.IsAuthenticated == true ? user.IsInRole("Admin") : IsSignatureValid();
        if (!allowed)
        {
            return Results.Unauthorized();
        }

        await synchronizer.RefreshAsync(cancellationToken);
        return Results.NoContent();
    })
    .AllowAnonymous();

    // Custom middleware for selective authentication
    if (builder.Environment.IsDevelopment())
    {
        app.UseMiddleware<TokenDebuggingMiddleware>();
    }
    app.UseMiddleware<SelectiveAuthenticationMiddleware>();
    app.UseMiddleware<TokenToHeaderMiddleware>();

    /// todo: enable this middleware after permissions are well defined
    app.UseMiddleware<PermissionVerificationMiddleware>();

    app.UseRateLimiter();

    app.MapReverseProxy(proxyPipeline =>
    {
        proxyPipeline.UseSessionAffinity();
        proxyPipeline.UseLoadBalancing();
        proxyPipeline.UsePassiveHealthChecks();
    });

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

namespace AliArshadPro.ApplicationManager.ApiGateway
{
    public partial class Program { }
}
