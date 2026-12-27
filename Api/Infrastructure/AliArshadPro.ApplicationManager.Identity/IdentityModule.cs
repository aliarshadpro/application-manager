using AliArshadPro.ApplicationManager.Application.CurrentUsers;
using AliArshadPro.ApplicationManager.Common.Interfaces.Authentication;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Identity.Permissions.Handlers;
using AliArshadPro.ApplicationManager.Identity.Permissions.Providers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Identity;

public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services)
    {
        services.AddScoped<ITenantService, TenantService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<ILoggedInUserService, LoggedInUserService>();

        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();

        return services;
    }
}
