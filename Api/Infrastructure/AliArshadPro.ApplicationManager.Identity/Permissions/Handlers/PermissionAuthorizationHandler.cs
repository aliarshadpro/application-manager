using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Identity.Permissions.Requirements;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace AliArshadPro.ApplicationManager.Identity.Permissions.Handlers;

public class PermissionAuthorizationHandler(
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager)
    : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (context.User == null)
        {
            return;
        }

        // 1) Check direct user permission claims first (preferred)
        var userPermissionClaims = context.User.Claims
            .Where(c => string.Equals(c.Type, "permission", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(c.Type, CustomClaimTypes.Permissions, StringComparison.OrdinalIgnoreCase))
            .Select(c => c.Value)
            .ToList();

        // Claims might be individual values or CSV in the 'permissions' claim
        var expanded = new List<string>();
        foreach (var val in userPermissionClaims)
        {
            if (val.Contains(','))
                expanded.AddRange(val.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));
            else
                expanded.Add(val);
        }

        if (expanded.Any(v => v.Equals(requirement.Permission, StringComparison.OrdinalIgnoreCase)))
        {
            context.Succeed(requirement);
            return;
        }

        // Temporary guardrail: allow well-known admin roles
        if (context.User.IsInRole("Admin") || context.User.IsInRole("Super Role"))
        {
            context.Succeed(requirement);
            return;
        }

        // Get all the roles the user belongs to and check if any of the roles has the permission required
        // for the authorization to succeed.
        var user = await userManager.GetUserAsync(context.User);
        if (user == null)
        {
            return;
        }

        var userRoleNames = await userManager.GetRolesAsync(user);
        var userRoles = roleManager.Roles.Where(x => userRoleNames.Contains(x.Name ?? string.Empty));

        foreach (var role in userRoles)
        {
            var roleClaims = await roleManager.GetClaimsAsync(role);
            var permissions = roleClaims.Where(x => x.Type.Equals(CustomClaimTypes.Permissions, StringComparison.OrdinalIgnoreCase) &&
                                                    x.Value.Equals(requirement.Permission, StringComparison.OrdinalIgnoreCase) &&
                                                    x.Issuer.Equals("LOCAL AUTHORITY", StringComparison.OrdinalIgnoreCase))
                .Select(x => x.Value);

            if (permissions.Any())
            {
                context.Succeed(requirement);
                return;
            }
        }
    }
}
