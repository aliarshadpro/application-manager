using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Common.Services.Transaction;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Roles.Commands;

/// <summary>
/// Handler for creating roles with comprehensive rollback support
/// </summary>
public class CreateRoleCommandWithRollbackHandler(
    RoleManager<ApplicationRole> roleManager,
    ApplicationDbContext context,
    ITenantService tenantService,
    RoleMapper roleMapper,
    ILogger<CreateRoleCommandWithRollbackHandler> logger,
    ILoggerFactory loggerFactory)
    : BaseTransactionalCommandHandler<CreateRoleCommandWithRollback, Response>(context, logger, loggerFactory)
{
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager ?? throw new ArgumentNullException(nameof(roleManager));
    private readonly ITenantService _tenantService = tenantService ?? throw new ArgumentNullException(nameof(tenantService));
    private readonly RoleMapper _roleMapper = roleMapper ?? throw new ArgumentNullException(nameof(roleMapper));

    protected override async Task<Response> ExecuteCommandAsync(
        CreateRoleCommandWithRollback request, 
        IRollbackContext rollbackContext, 
        CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating role {RoleName} for tenant {TenantId}", 
            request.CreateRole.Name, _tenantService.TenantId);

        // Step 1: Create the role entity
        var role = _roleMapper.CreateRoleRequestToApplicationRole(request.CreateRole);
        role.TenantId = _tenantService.TenantId;

        Logger.LogDebug("Creating role entity with ID {RoleId}", role.Id);
        var createResult = await _roleManager.CreateAsync(role);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(", ", createResult.Errors.Select(x => x.Description));
            Logger.LogWarning("Failed to create role: {Errors}", errors);
            return Response.Fail(errors);
        }

        // Register rollback for role creation
        rollbackContext.RegisterRollbackAction(
            async (ct) =>
            {
                Logger.LogInformation("Rolling back role creation for role ID {RoleId}", role.Id);
                var roleToDelete = await _roleManager.FindByIdAsync(role.Id.ToString());
                if (roleToDelete != null)
                {
                    await _roleManager.DeleteAsync(roleToDelete);
                    Logger.LogInformation("Successfully rolled back role creation");
                }
            },
            $"Delete created role {role.Name} (ID: {role.Id})",
            priority: 10
        );

        Logger.LogInformation("Role created successfully with ID {RoleId}", role.Id);

        // Step 2: Assign permissions if specified
        if (request.CreateRole.PermissionIds?.Any() == true)
        {
            Logger.LogDebug("Assigning {PermissionCount} permissions to role {RoleId}", 
                request.CreateRole.PermissionIds.Count, role.Id);

            // Capture original permissions state (empty in this case)
            var originalPermissions = new List<Permission>();

            var permissions = await ((ApplicationDbContext)Context).Permissions
                .Where(p => request.CreateRole.PermissionIds.Contains(p.Id))
                .ToListAsync(cancellationToken);

            if (permissions.Count != request.CreateRole.PermissionIds.Count)
            {
                var foundIds = permissions.Select(p => p.Id).ToList();
                var missingIds = request.CreateRole.PermissionIds.Except(foundIds).ToList();
                Logger.LogWarning("Some permissions not found: {MissingPermissionIds}", 
                    string.Join(", ", missingIds));
                
                return Response.Fail($"Some permissions not found: {string.Join(", ", missingIds)}");
            }

            // Assign permissions to role using pure Entity Framework
            Logger.LogDebug("Assigning {PermissionCount} permissions to new role {RoleId}", permissions.Count, role.Id);
            
            // For a new role, Permissions collection should be empty, but let's be safe
            var currentPermissionIds = role.Permissions.Select(p => p.Id).ToHashSet();
            var permissionsToAdd = permissions.Where(p => !currentPermissionIds.Contains(p.Id)).ToList();
            
            foreach (var permission in permissionsToAdd)
            {
                role.Permissions.Add(permission);
                Logger.LogTrace("Added permission {PermissionId} to new role {RoleId}", permission.Id, role.Id);
            }
            
            // Save changes if there are permissions to add
            if (permissionsToAdd.Any())
            {
                await Context.SaveChangesAsync(cancellationToken);
                Logger.LogInformation("Added {PermissionCount} permissions to new role {RoleId}", 
                    permissionsToAdd.Count, role.Id);
            }
            else
            {
                Logger.LogDebug("No permissions to add for role {RoleId}", role.Id);
            }
            
            var updateResult = IdentityResult.Success;

            if (!updateResult.Succeeded)
            {
                var errors = string.Join(", ", updateResult.Errors.Select(x => x.Description));
                Logger.LogWarning("Failed to assign permissions to role: {Errors}", errors);
                return Response.Fail(errors);
            }

            // Register rollback for permission assignment
            rollbackContext.RegisterRollbackAction(
                async (ct) =>
                {
                    Logger.LogInformation("Rolling back permission assignment for role ID {RoleId}", role.Id);
                    
                    // Re-fetch the role with current permissions
                    var roleToUpdate = await ((ApplicationDbContext)Context).Roles
                        .Include(r => r.Permissions)
                        .FirstOrDefaultAsync(r => r.Id == role.Id, ct);
                        
                    if (roleToUpdate != null)
                    {
                        // Clear current permissions
                        roleToUpdate.Permissions.Clear();
                        
                        // Restore original permissions (should be empty for new role)
                        foreach (var originalPermission in originalPermissions)
                        {
                            // Re-fetch the permission to ensure it's tracked by the context
                            var permission = await ((ApplicationDbContext)Context).Permissions
                                .FirstOrDefaultAsync(p => p.Id == originalPermission.Id, ct);
                            if (permission != null)
                            {
                                roleToUpdate.Permissions.Add(permission);
                            }
                        }
                        
                        await Context.SaveChangesAsync(ct);
                        Logger.LogInformation("Successfully rolled back permission assignment");
                    }
                },
                $"Remove permissions from role {role.Name} (ID: {role.Id})",
                priority: 5
            );

            Logger.LogInformation("Successfully assigned {PermissionCount} permissions to role {RoleId}", 
                permissions.Count, role.Id);
        }

        // Step 3: Save changes to context (for any additional context-based operations)
        await Context.SaveChangesAsync(cancellationToken);

        Logger.LogInformation("Role creation completed successfully for role {RoleName} (ID: {RoleId})", 
            role.Name, role.Id);

        return Response.Success("Role created successfully with all permissions assigned.");
    }
}