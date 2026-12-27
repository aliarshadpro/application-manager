using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.CurrentUsers;

public interface ILoggedInUserService
{
    Task<ApplicationUser> GetCurrentUserAsync();

    Task<IEnumerable<ApplicationRole>> GetCurrentUserRolesAsync();

    Task<IEnumerable<string>> GetCurrentUserPermissionNamesAsync();

    Task<IEnumerable<string>> GetCurrentUserPermissionValuesAsync();

    Task<Tenant> GetCurrentUserTenantAsync();

    Task<TenantSubscription?> GetCurrentUserTenantSubscriptionAsync();

    Task<SubscriptionPlan?> GetCurrentUserSubscriptionAsync();
}
