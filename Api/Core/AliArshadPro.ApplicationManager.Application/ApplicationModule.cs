using AliArshadPro.ApplicationManager.Application.Mappings;

namespace AliArshadPro.ApplicationManager.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register Mapperly mappers
        services.AddTransient<ApplicationMapper>();
        services.AddTransient<RoleMapper>();
        services.AddTransient<PermissionMapper>();
        services.AddTransient<ServiceMapper>();
        services.AddTransient<ClusterMapper>();
        services.AddTransient<UserMapper>();
        services.AddTransient<TenantMapper>();
        services.AddTransient<Mappings.SubscriptionPlanMapper>();
        services.AddTransient<TenantSubscriptionMapper>();
        services.AddTransient<ProxyRouteMapper>();

        return services;
    }
}
