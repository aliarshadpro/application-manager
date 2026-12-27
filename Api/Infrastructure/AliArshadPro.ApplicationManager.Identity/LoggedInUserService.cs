using AliArshadPro.ApplicationManager.Application.CurrentUsers;
using AliArshadPro.ApplicationManager.Common.Interfaces.Authentication;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Identity;

public class LoggedInUserService(IHttpContextAccessor httpContext, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, ICurrentUserService currentUserService, ApplicationDbContext context) : ILoggedInUserService
{
    private readonly IHttpContextAccessor _ = httpContext;

    public async Task<ApplicationUser> GetCurrentUserAsync()
    {
        var user = await GetLoggedInUserAsync();
        user.Tenant = await GetCurrentUserTenant() ?? new Tenant();
        user.TenantSubscription = await GetCurrentUserTenantSubscriptionAsync();

        return user;
    }

    public async Task<IEnumerable<ApplicationRole>> GetCurrentUserRolesAsync()
    {
        var currentUser = await GetLoggedInUserAsync();
        return await GetUserRolesAsync(currentUser);
    }

    public async Task<IEnumerable<string>> GetCurrentUserPermissionNamesAsync()
    {
        return await GetCurrentUserPermission()
            .Select(p => p.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<string>> GetCurrentUserPermissionValuesAsync()
    {
        return await GetCurrentUserPermission()
            .Select(p => p.Value)
            .ToListAsync();
    }

    public async Task<Tenant> GetCurrentUserTenantAsync()
    {
        return await GetCurrentUserTenant() ?? throw new InvalidOperationException("No Tenant Found In The Current User");
    }

    public async Task<TenantSubscription?> GetCurrentUserTenantSubscriptionAsync()
    {
        return await GetCurrentUserTenantSubscription();
    }

    public async Task<SubscriptionPlan?> GetCurrentUserSubscriptionAsync()
    {
        var tenantSubscription = await GetCurrentUserTenantSubscription();
        if (tenantSubscription == null)
        {
            return null;
        }

        return await context.SubscriptionPlans
            .AsNoTracking()
            .SingleOrDefaultAsync(s => s.Id == tenantSubscription.SubscriptionPlanId);
    }

    private async Task<ApplicationUser> GetLoggedInUserAsync()
    {
        var userId = GetUserId();

        if (userId.Equals(Guid.Empty))
            throw new InvalidOperationException("User is not logged in.");

        var user = await userManager.FindByIdAsync(userId.ToString());

        return user ?? throw new KeyNotFoundException($"UserId cannot be null");
    }

    private async Task<IEnumerable<ApplicationRole>> GetUserRolesAsync(ApplicationUser user)
    {
        var userRoles = await userManager.GetRolesAsync(user);
        return await roleManager.Roles
            .AsNoTracking()
            .Where(x => userRoles.Contains(x.Name ?? ""))
            .ToListAsync();
    }

    private IQueryable<Permission> GetCurrentUserPermission()
    {
        var userId = GetUserId();

        // Super optimized single query - minimal database roundtrips
        return context.Permissions
            .AsNoTracking()
            .Where(p =>
                // Direct user permissions
                p.UserPermissions.Any(u => u.Id == userId) ||
                // Role-based permissions with tenant isolation
                p.RolePermissions.Any(r =>
                    context.UserRoles
                        .Where(ur => ur.UserId == userId)
                        .Join(context.Roles.Where(role => role.Id == r.Id),
                            ur => ur.RoleId,
                            role => role.Id,
                            (ur, role) => new { ur.UserId, role.TenantId })
                        .Join(context.Users.Where(u => u.Id == userId),
                            x => x.UserId,
                            u => u.Id,
                            (x, u) => x.TenantId == u.TenantId)
                        .Any()
                )
            );
    }

    private async Task<Tenant?> GetCurrentUserTenant()
    {
        var currentUser = await GetLoggedInUserAsync();
        return await context.Tenants
            .AsNoTracking()
            .SingleOrDefaultAsync(t => t.Id == currentUser.TenantId);
    }

    private async Task<TenantSubscription?> GetCurrentUserTenantSubscription()
    {
        var currentUser = await GetLoggedInUserAsync();
        return await context.TenantSubscriptions
            .AsNoTracking()
            .Include(ts => ts.SubscriptionPlan)
            .SingleOrDefaultAsync(s => s.Id == currentUser.TenantSubscriptionId);
    }

    private Guid GetUserId()
    {
        return !currentUserService.IsAuthenticated ?
            throw new InvalidOperationException("User is not logged in.") :
            currentUserService.UserId;
    }

    /// <summary>
    /// Custom equality comparer for Permission entities to ensure uniqueness by Id
    /// </summary>
    private class PermissionEqualityComparer : IEqualityComparer<Permission>
    {
        public bool Equals(Permission? x, Permission? y)
        {
            if (x == null && y == null) return true;
            if (x == null || y == null) return false;
            return x.Id == y.Id;
        }

        public int GetHashCode(Permission obj)
        {
            return obj.Id.GetHashCode();
        }
    }
}
