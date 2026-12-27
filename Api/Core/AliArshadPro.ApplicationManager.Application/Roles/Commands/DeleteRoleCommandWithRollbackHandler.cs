using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Common.Services.Transaction;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Roles.Commands;

/// <summary>
/// Handler for deleting roles with comprehensive rollback support
/// </summary>
public class DeleteRoleCommandWithRollbackHandler(
    RoleManager<ApplicationRole> roleManager,
    ApplicationDbContext context,
    ILogger<DeleteRoleCommandWithRollbackHandler> logger,
    ILoggerFactory loggerFactory)
    : BaseTransactionalCommandHandler<DeleteRoleCommandWithRollback, Response>(context, logger, loggerFactory)
{
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager ?? throw new ArgumentNullException(nameof(roleManager));

    protected override async Task<Response> ExecuteCommandAsync(
        DeleteRoleCommandWithRollback request,
        IRollbackContext rollbackContext,
        CancellationToken cancellationToken)
    {
        Logger.LogInformation("Deleting role {RoleId}", request.Id);

        // Step 1: Find the role to delete
        var role = await _roleManager.FindByIdAsync(request.Id.ToString());
        if (role == null)
        {
            Logger.LogWarning("Role {RoleId} not found", request.Id);
            return Response.Fail("Role not found.");
        }

        // Step 2: Check for dependencies (users assigned to this role)
        var usersWithRole = await ((ApplicationDbContext)Context).UserRoles
            .Where(ur => ur.RoleId == role.Id)
            .CountAsync(cancellationToken);

        if (usersWithRole > 0)
        {
            Logger.LogWarning("Cannot delete role {RoleId} - {UserCount} users are assigned to this role", 
                role.Id, usersWithRole);
            return Response.Fail($"Cannot delete role. {usersWithRole} users are currently assigned to this role.");
        }

        // Step 3: Capture complete role state for rollback
        var roleSnapshot = new ApplicationRole
        {
            Id = role.Id,
            Name = role.Name,
            NormalizedName = role.NormalizedName,
            TenantId = role.TenantId,
            ConcurrencyStamp = role.ConcurrencyStamp,
            Permissions = role.Permissions?.ToList() ?? new List<Permission>()
        };

        Logger.LogDebug("Captured role snapshot for rollback: {RoleName} with {PermissionCount} permissions", 
            roleSnapshot.Name, roleSnapshot.Permissions.Count);

        // Step 4: Register rollback operation to restore the deleted role
        rollbackContext.RegisterRollbackAction(
            async (ct) =>
            {
                Logger.LogInformation("Rolling back role deletion for role ID {RoleId}", roleSnapshot.Id);
                
                try
                {
                    // Recreate the role
                    var restoredRole = new ApplicationRole
                    {
                        Id = roleSnapshot.Id,
                        Name = roleSnapshot.Name,
                        NormalizedName = roleSnapshot.NormalizedName,
                        TenantId = roleSnapshot.TenantId,
                        ConcurrencyStamp = Guid.NewGuid().ToString() // New concurrency stamp
                    };

                    var createResult = await _roleManager.CreateAsync(restoredRole);
                    if (createResult.Succeeded && roleSnapshot.Permissions.Any())
                    {
                        // Restore permissions
                        restoredRole.Permissions = roleSnapshot.Permissions;
                        await _roleManager.UpdateAsync(restoredRole);
                    }

                    Logger.LogInformation("Successfully restored deleted role {RoleName} (ID: {RoleId})", 
                        roleSnapshot.Name, roleSnapshot.Id);
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Failed to restore deleted role {RoleId} during rollback", roleSnapshot.Id);
                    throw;
                }
            },
            $"Restore deleted role {roleSnapshot.Name} (ID: {role.Id})",
            priority: 10
        );

        // Step 5: Perform the deletion
        Logger.LogDebug("Executing role deletion for role {RoleId}", role.Id);
        var deleteResult = await _roleManager.DeleteAsync(role);

        if (!deleteResult.Succeeded)
        {
            var errors = string.Join(", ", deleteResult.Errors.Select(x => x.Description));
            Logger.LogWarning("Failed to delete role: {Errors}", errors);
            return Response.Fail(errors);
        }

        // Step 6: Save changes to context
        await Context.SaveChangesAsync(cancellationToken);

        Logger.LogInformation("Role deletion completed successfully for role {RoleName} (ID: {RoleId})", 
            roleSnapshot.Name, role.Id);

        return Response.Success("Role deleted successfully.");
    }
}