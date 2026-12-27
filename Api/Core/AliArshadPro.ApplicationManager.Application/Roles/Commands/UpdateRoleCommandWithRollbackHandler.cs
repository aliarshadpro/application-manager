using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Common.Services.Transaction;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Roles.Commands;

/// <summary>
/// Handler for updating roles with comprehensive rollback support
/// </summary>
public class UpdateRoleCommandWithRollbackHandler(
    RoleManager<ApplicationRole> roleManager,
    ApplicationDbContext context,
    ITenantService tenantService,
    RoleMapper roleMapper,
    ILogger<UpdateRoleCommandWithRollbackHandler> logger,
    ILoggerFactory loggerFactory) : BaseTransactionalCommandHandler<UpdateRoleCommandWithRollback, Response<RoleDto>>(context, logger, loggerFactory)
{
    //private readonly RoleManager<ApplicationRole> _roleManager = roleManager ?? throw new ArgumentNullException(nameof(roleManager));
    //private readonly ITenantService _tenantService = tenantService ?? throw new ArgumentNullException(nameof(tenantService));
    //private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    protected override async Task<Response<RoleDto>> ExecuteCommandAsync(
        UpdateRoleCommandWithRollback request,
        IRollbackContext rollbackContext,
        CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating role {RoleId} for tenant {TenantId}",
            request.UpdateRole.Id, tenantService.TenantId);

        // Step 1: Find the existing role with permissions loaded  
        // Use AsNoTracking to avoid EF tracking issues initially
        var roleSnapshot = await ((ApplicationDbContext)Context).Roles
            .Include(r => r.Permissions)
            .AsNoTracking()
            .SingleOrDefaultAsync(r => r.Id == request.UpdateRole.Id, cancellationToken);

        if (roleSnapshot == null)
        {
            Logger.LogWarning("Role {RoleId} not found", request.UpdateRole.Id);
            return Response<RoleDto>.Fail("Role not found.");
        }

        // Step 2: Capture original state for rollback
        var originalRole = new ApplicationRole
        {
            Id = roleSnapshot.Id,
            Name = roleSnapshot.Name,
            NormalizedName = roleSnapshot.NormalizedName,
            TenantId = roleSnapshot.TenantId,
            Permissions = roleSnapshot.Permissions?.ToList() ?? new List<Permission>()
        };

        Logger.LogDebug("Captured original role state for rollback: {RoleName}", originalRole.Name);

        // Register rollback for role property changes
        rollbackContext.RegisterRollbackAction(
            async (ct) =>
            {
                Logger.LogInformation("Rolling back role property changes for role ID {RoleId}", originalRole.Id);
                var roleToRestore = await roleManager.FindByIdAsync(originalRole.Id.ToString());
                if (roleToRestore != null)
                {
                    roleToRestore.Name = originalRole.Name;
                    roleToRestore.TenantId = originalRole.TenantId;
                    roleToRestore.NormalizedName = originalRole.NormalizedName;
                    await roleManager.UpdateAsync(roleToRestore);
                    Logger.LogInformation("Successfully rolled back role properties");
                }
            },
            $"Restore original properties for role {originalRole.Name} (ID: {originalRole.Id})",
            priority: 7
        );

        // Step 3: Update role properties using RoleManager
        var roleToUpdate = await roleManager.FindByIdAsync(roleSnapshot.Id.ToString());
        if (roleToUpdate == null)
        {
            Logger.LogWarning("Role {RoleId} not found for update", roleSnapshot.Id);
            return Response<RoleDto>.Fail("Role not found.");
        }

        // Update basic properties
        roleToUpdate.Name = request.UpdateRole.Name;
        roleToUpdate.TenantId = tenantService.TenantId;
        roleToUpdate.ModifiedDate = DateTime.UtcNow;

        Logger.LogDebug("Updating role properties for role {RoleId}", roleSnapshot.Id);

        // Update the role using RoleManager
        var updateResult = await roleManager.UpdateAsync(roleToUpdate);
        if (!updateResult.Succeeded)
        {
            var errors = string.Join(", ", updateResult.Errors.Select(x => x.Description));
            Logger.LogWarning("Failed to update role properties: {Errors}", errors);
            return Response<RoleDto>.Fail(errors);
        }

        Logger.LogInformation("Role properties updated successfully for role {RoleId}", roleSnapshot.Id);

        // Step 4: Update permissions if specified using pure EF Core
        if (request.UpdateRole.PermissionIds?.Any() == true)
        {
            Logger.LogDebug("Updating {PermissionCount} permissions for role {RoleId}",
                request.UpdateRole.PermissionIds.Count, roleSnapshot.Id);

            // Get the new permission IDs we want to assign
            var newPermissionIds = request.UpdateRole.PermissionIds.ToHashSet();

            // Load the permissions we want to assign
            var newPermissions = await ((ApplicationDbContext)Context).Permissions
                .Where(p => newPermissionIds.Contains(p.Id))
                .ToListAsync(cancellationToken);

            if (newPermissions.Count != newPermissionIds.Count)
            {
                var foundIds = newPermissions.Select(p => p.Id).ToList();
                var missingIds = newPermissionIds.Except(foundIds).ToList();
                Logger.LogWarning("Some permissions not found: {MissingPermissionIds}",
                    string.Join(", ", missingIds));

                return Response<RoleDto>.Fail($"Some permissions not found: {string.Join(", ", missingIds)}");
            }

            // Register rollback for permission changes
            var originalPermissionIds = originalRole.Permissions.Select(p => p.Id).ToList();
            rollbackContext.RegisterRollbackAction(
                async (ct) =>
                {
                    Logger.LogInformation("Rolling back permission changes for role ID {RoleId}", originalRole.Id);

                    // Use a fresh context to avoid tracking issues during rollback
                    await using var rollbackContext = new ApplicationDbContext(
                        new DbContextOptionsBuilder<ApplicationDbContext>()
                            .UseNpgsql(Context.Database.GetConnectionString())
                            .Options);

                    var roleToRestore = await rollbackContext.Roles
                        .Include(r => r.Permissions)
                        .SingleOrDefaultAsync(r => r.Id == originalRole.Id, ct);

                    if (roleToRestore != null)
                    {
                        // Clear current permissions
                        roleToRestore.Permissions.Clear();

                        // Restore original permissions
                        if (originalPermissionIds.Any())
                        {
                            var originalPermissions = await rollbackContext.Permissions
                                .Where(p => originalPermissionIds.Contains(p.Id))
                                .ToListAsync(ct);

                            foreach (var permission in originalPermissions)
                            {
                                roleToRestore.Permissions.Add(permission);
                            }
                        }

                        await rollbackContext.SaveChangesAsync(ct);
                        Logger.LogInformation("Successfully rolled back permission changes");
                    }
                },
                $"Restore original permissions for role {roleSnapshot.Name} (ID: {roleSnapshot.Id})",
                priority: 5
            );

            // Now update the permissions using EF Core
            // We need to work with a tracked entity for this
            var trackedRole = await ((ApplicationDbContext)Context).Roles
                .Include(r => r.Permissions)
                .SingleOrDefaultAsync(r => r.Id == roleSnapshot.Id, cancellationToken);

            if (trackedRole != null)
            {
                // Clear existing permissions
                trackedRole.Permissions.Clear();

                // Add new permissions
                foreach (var permission in newPermissions)
                {
                    trackedRole.Permissions.Add(permission);
                }

                // Save the permission changes
                await Context.SaveChangesAsync(cancellationToken);

                Logger.LogInformation("Updated permissions for role {RoleId}: assigned {PermissionCount} permissions",
                    roleSnapshot.Id, newPermissions.Count);
            }
        }
        else
        {
            // If no permissions specified, clear existing permissions
            if (originalRole.Permissions.Any())
            {
                Logger.LogDebug("Clearing existing permissions for role {RoleId}", roleSnapshot.Id);

                // Register rollback for permission clearing
                var originalPermissionIds = originalRole.Permissions.Select(p => p.Id).ToList();
                rollbackContext.RegisterRollbackAction(
                    async (ct) =>
                    {
                        Logger.LogInformation("Rolling back permission clearing for role ID {RoleId}", originalRole.Id);

                        // Use a fresh context to avoid tracking issues during rollback
                        await using var rollbackContext = new ApplicationDbContext(
                            new DbContextOptionsBuilder<ApplicationDbContext>()
                                .UseNpgsql(Context.Database.GetConnectionString())
                                .Options);

                        var roleToRestore = await rollbackContext.Roles
                            .Include(r => r.Permissions)
                            .SingleOrDefaultAsync(r => r.Id == originalRole.Id, ct);

                        if (roleToRestore != null && originalPermissionIds.Any())
                        {
                            var originalPermissions = await rollbackContext.Permissions
                                .Where(p => originalPermissionIds.Contains(p.Id))
                                .ToListAsync(ct);

                            foreach (var permission in originalPermissions)
                            {
                                roleToRestore.Permissions.Add(permission);
                            }

                            await rollbackContext.SaveChangesAsync(ct);
                        }

                        Logger.LogInformation("Successfully rolled back permission clearing");
                    },
                    $"Restore cleared permissions for role {roleSnapshot.Name} (ID: {roleSnapshot.Id})",
                    priority: 5
                );

                // Clear permissions using EF Core
                var trackedRole = await ((ApplicationDbContext)Context).Roles
                    .Include(r => r.Permissions)
                    .SingleOrDefaultAsync(r => r.Id == roleSnapshot.Id, cancellationToken);

                if (trackedRole != null)
                {
                    trackedRole.Permissions.Clear();
                    await Context.SaveChangesAsync(cancellationToken);
                    Logger.LogInformation("Successfully cleared permissions for role {RoleId}", roleSnapshot.Id);
                }
            }
        }

        // Step 5: Return the updated role
        // Fetch the updated role with all its relationships using AsNoTracking for the response
        var updatedRole = await ((ApplicationDbContext)Context).Roles
            .Include(r => r.Permissions)
            .AsNoTracking()
            .SingleOrDefaultAsync(r => r.Id == roleSnapshot.Id, cancellationToken);

        if (updatedRole == null)
        {
            Logger.LogWarning("Could not fetch updated role {RoleId}", roleSnapshot.Id);
            return Response<RoleDto>.Fail("Failed to fetch updated role.");
        }

        Logger.LogInformation("Role update completed successfully for role {RoleName} (ID: {RoleId})",
            updatedRole.Name, updatedRole.Id);

        var roleDto = roleMapper.ApplicationRoleToRoleDto(updatedRole);
        return Response<RoleDto>.Success(roleDto, "Role updated successfully.");
    }
}