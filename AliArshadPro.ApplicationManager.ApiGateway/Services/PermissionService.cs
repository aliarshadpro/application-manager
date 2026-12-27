using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.ApiGateway.Services;

public class PermissionService(ApplicationDbContext context, ILogger<PermissionService> logger)
    : IPermissionService
{
    public async Task<Dictionary<string, Permission>> GetPermissionsByNamesAsync(IEnumerable<string> permissionNames)
    {
        try
        {
            if (!permissionNames.Any())
                return new Dictionary<string, Permission>();

            var permissions = await context.Permissions
                .AsNoTracking()
                .Where(p => permissionNames.Contains(p.Name))
                .ToDictionaryAsync(p => p.Name, p => p);

            logger.LogInformation("Retrieved {Count} permissions from database out of {RequestedCount} requested",
                permissions.Count, permissionNames.Count());

            return permissions;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching permissions from database for names: {PermissionNames}",
                string.Join(", ", permissionNames));
            return new Dictionary<string, Permission>();
        }
    }

    public async Task<IReadOnlyList<Permission>> GetMappedPermissionsAsync(HttpVerbs httpVerb) =>
        await context.Permissions
            .AsNoTracking()
            .Where(p => p.HttpVerb == httpVerb && p.IsActive && p.ApiEndpoint != "")
            .ToListAsync();
}