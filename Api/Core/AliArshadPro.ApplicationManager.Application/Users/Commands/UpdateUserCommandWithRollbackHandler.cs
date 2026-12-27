using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using AliArshadPro.ApplicationManager.Common.Services.Transaction;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.Users.Commands;

/// <summary>
/// Handler for updating users with comprehensive rollback support
/// </summary>
public class UpdateUserCommandWithRollbackHandler(
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager,
    ApplicationDbContext context,
    ITenantService tenantService,
    UserMapper userMapper,
    ILogger<UpdateUserCommandWithRollbackHandler> logger,
    ILoggerFactory loggerFactory) : BaseTransactionalCommandHandler<UpdateUserCommandWithRollback, Response<UserDto>>(context, logger, loggerFactory)
{
    protected override async Task<Response<UserDto>> ExecuteCommandAsync(
        UpdateUserCommandWithRollback request,
        IRollbackContext rollbackContext,
        CancellationToken cancellationToken)
    {
        Logger.LogInformation("Updating user {UserId} for tenant {TenantId}",
            request.UpdateUser.Id, tenantService.TenantId);

        TenantSubscription? tenantSubscription = null;
        if (request.UpdateUser.TenantSubscriptionId.HasValue)
        {
            tenantSubscription = await ((ApplicationDbContext)Context).TenantSubscriptions
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    ts => ts.Id == request.UpdateUser.TenantSubscriptionId.Value &&
                          ts.TenantId == tenantService.TenantId,
                    cancellationToken);

            if (tenantSubscription == null)
            {
                Logger.LogWarning("Tenant subscription {TenantSubscriptionId} not found for tenant {TenantId}",
                    request.UpdateUser.TenantSubscriptionId, tenantService.TenantId);
                return Response<UserDto>.Fail("Selected tenant subscription was not found for this tenant.");
            }

            if (tenantSubscription.MaxSeats.HasValue)
            {
                var assignedCount = await ((ApplicationDbContext)Context).Users
                    .CountAsync(u => u.TenantSubscriptionId == tenantSubscription.Id && u.Id != request.UpdateUser.Id, cancellationToken);

                if (assignedCount >= tenantSubscription.MaxSeats.Value)
                {
                    Logger.LogWarning("Tenant subscription {TenantSubscriptionId} has no remaining seats", tenantSubscription.Id);
                    return Response<UserDto>.Fail("Selected tenant subscription has no remaining seats.");
                }
            }
        }

        // Step 1: Find the existing user with permissions loaded
        // Use AsNoTracking to avoid EF tracking issues initially
        var userSnapshot = await ((ApplicationDbContext)Context).Users
            .Include(u => u.Permissions)
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.Id == request.UpdateUser.Id, cancellationToken);

        if (userSnapshot == null)
        {
            Logger.LogWarning("User {UserId} not found", request.UpdateUser.Id);
            return Response<UserDto>.Fail("User not found.");
        }

        // Get original roles for rollback
        var originalRoles = await userManager.GetRolesAsync(userSnapshot);

        // Step 2: Capture original state for rollback
        var originalUser = new ApplicationUser
        {
            Id = userSnapshot.Id,
            UserName = userSnapshot.UserName,
            Email = userSnapshot.Email,
            FirstName = userSnapshot.FirstName,
            LastName = userSnapshot.LastName,
            DisplayName = userSnapshot.DisplayName,
            PhoneNumber = userSnapshot.PhoneNumber,
            EmailConfirmed = userSnapshot.EmailConfirmed,
            TenantId = userSnapshot.TenantId,
            TenantSubscriptionId = userSnapshot.TenantSubscriptionId,
            Permissions = userSnapshot.Permissions?.ToList() ?? new List<Permission>()
        };

        Logger.LogDebug("Captured original user state for rollback: {Email}", originalUser.Email);

        // Register rollback for user property changes
        rollbackContext.RegisterRollbackAction(
            async (ct) =>
            {
                Logger.LogInformation("Rolling back user property changes for user ID {UserId}", originalUser.Id);
                var userToRestore = await userManager.FindByIdAsync(originalUser.Id.ToString());
                if (userToRestore != null)
                {
                    userToRestore.UserName = originalUser.UserName;
                    userToRestore.Email = originalUser.Email;
                    userToRestore.FirstName = originalUser.FirstName;
                    userToRestore.LastName = originalUser.LastName;
                    userToRestore.DisplayName = originalUser.DisplayName;
                    userToRestore.PhoneNumber = originalUser.PhoneNumber;
                    userToRestore.EmailConfirmed = originalUser.EmailConfirmed;
                    userToRestore.TenantId = originalUser.TenantId;
                    userToRestore.TenantSubscriptionId = originalUser.TenantSubscriptionId;
                    await userManager.UpdateAsync(userToRestore);
                    Logger.LogInformation("Successfully rolled back user properties");
                }
            },
            $"Restore original properties for user {originalUser.Email} (ID: {originalUser.Id})",
            priority: 7
        );

        // Step 3: Update user properties using UserManager
        var userToUpdate = await userManager.FindByIdAsync(userSnapshot.Id.ToString());
        if (userToUpdate == null)
        {
            Logger.LogWarning("User {UserId} not found for update", userSnapshot.Id);
            return Response<UserDto>.Fail("User not found.");
        }

        // Update basic properties
        userToUpdate.UserName = request.UpdateUser.UserName;
        userToUpdate.Email = request.UpdateUser.Email;
        userToUpdate.FirstName = request.UpdateUser.FirstName;
        userToUpdate.LastName = request.UpdateUser.LastName;
        userToUpdate.DisplayName = request.UpdateUser.DisplayName;
        userToUpdate.PhoneNumber = request.UpdateUser.PhoneNumber;
        userToUpdate.EmailConfirmed = request.UpdateUser.EmailConfirmed;
        userToUpdate.TenantId = tenantService.TenantId;
        userToUpdate.TenantSubscriptionId = tenantSubscription?.Id;

        Logger.LogDebug("Updating user properties for user {UserId}", userSnapshot.Id);

        // Update the user using UserManager
        var updateResult = await userManager.UpdateAsync(userToUpdate);
        if (!updateResult.Succeeded)
        {
            var errors = string.Join(", ", updateResult.Errors.Select(x => x.Description));
            Logger.LogWarning("Failed to update user properties: {Errors}", errors);
            return Response<UserDto>.Fail(errors);
        }

        Logger.LogInformation("User properties updated successfully for user {UserId}", userSnapshot.Id);

        // Step 4: Update roles if specified
        if (request.UpdateUser.RolesId.Any() || originalRoles.Any())
        {
            Logger.LogDebug("Updating roles for user {UserId}", userSnapshot.Id);

            // Register rollback for role changes
            rollbackContext.RegisterRollbackAction(
                async (ct) =>
                {
                    Logger.LogInformation("Rolling back role changes for user ID {UserId}", originalUser.Id);
                    var userToRestore = await userManager.FindByIdAsync(originalUser.Id.ToString());
                    if (userToRestore != null)
                    {
                        // Remove current roles and restore original ones
                        var currentRoles = await userManager.GetRolesAsync(userToRestore);
                        if (currentRoles.Any())
                        {
                            await userManager.RemoveFromRolesAsync(userToRestore, currentRoles);
                        }

                        if (originalRoles.Any())
                        {
                            await userManager.AddToRolesAsync(userToRestore, originalRoles);
                        }

                        Logger.LogInformation("Successfully rolled back role changes");
                    }
                },
                $"Restore original roles for user {userSnapshot.Email} (ID: {userSnapshot.Id})",
                priority: 6
            );

            // Update roles
            var rolesToAdd = await roleManager.Roles
                .Where(role => request.UpdateUser.RolesId.Contains(role.Id))
                .Where(role => role.Name != null && role.Name != string.Empty)
                .Select(role => role.Name!)
                .ToListAsync(cancellationToken);

            var currentRoles = await userManager.GetRolesAsync(userToUpdate);
            if (currentRoles.Any())
            {
                await userManager.RemoveFromRolesAsync(userToUpdate, currentRoles);
            }

            if (request.UpdateUser.RolesId.Any())
            {
                var roleResult = await userManager.AddToRolesAsync(userToUpdate, rolesToAdd);
                if (!roleResult.Succeeded)
                {
                    var errors = string.Join(", ", roleResult.Errors.Select(x => x.Description));
                    Logger.LogWarning("Failed to update user roles: {Errors}", errors);
                    return Response<UserDto>.Fail(errors);
                }
            }

            Logger.LogInformation("Successfully updated roles for user {UserId}", userSnapshot.Id);
        }

        // Step 5: Update permissions if specified using pure EF Core
        if (request.UpdateUser.PermissionIds?.Any() == true)
        {
            Logger.LogDebug("Updating {PermissionCount} permissions for user {UserId}",
                request.UpdateUser.PermissionIds.Count, userSnapshot.Id);

            // Get the new permission IDs we want to assign
            var newPermissionIds = request.UpdateUser.PermissionIds.ToHashSet();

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

                return Response<UserDto>.Fail($"Some permissions not found: {string.Join(", ", missingIds)}");
            }

            // Register rollback for permission changes
            var originalPermissionIds = originalUser.Permissions.Select(p => p.Id).ToList();
            rollbackContext.RegisterRollbackAction(
                async (ct) =>
                {
                    Logger.LogInformation("Rolling back permission changes for user ID {UserId}", originalUser.Id);

                    // Use a fresh context to avoid tracking issues during rollback
                    await using var rollbackContext = new ApplicationDbContext(
                        new DbContextOptionsBuilder<ApplicationDbContext>()
                            .UseNpgsql(Context.Database.GetConnectionString())
                            .Options);

                    var userToRestore = await rollbackContext.Users
                        .Include(u => u.Permissions)
                        .SingleOrDefaultAsync(u => u.Id == originalUser.Id, ct);

                    if (userToRestore != null)
                    {
                        // Clear current permissions
                        userToRestore.Permissions.Clear();

                        // Restore original permissions
                        if (originalPermissionIds.Any())
                        {
                            var originalPermissions = await rollbackContext.Permissions
                                .Where(p => originalPermissionIds.Contains(p.Id))
                                .ToListAsync(ct);

                            foreach (var permission in originalPermissions)
                            {
                                userToRestore.Permissions.Add(permission);
                            }
                        }

                        await rollbackContext.SaveChangesAsync(ct);
                        Logger.LogInformation("Successfully rolled back permission changes");
                    }
                },
                $"Restore original permissions for user {userSnapshot.Email} (ID: {userSnapshot.Id})",
                priority: 5
            );

            // Now update the permissions using EF Core
            // We need to work with a tracked entity for this
            var trackedUser = await ((ApplicationDbContext)Context).Users
                .Include(u => u.Permissions)
                .SingleOrDefaultAsync(u => u.Id == userSnapshot.Id, cancellationToken);

            if (trackedUser != null)
            {
                // Clear existing permissions
                trackedUser.Permissions.Clear();

                // Add new permissions
                foreach (var permission in newPermissions)
                {
                    trackedUser.Permissions.Add(permission);
                }

                // Save the permission changes
                await Context.SaveChangesAsync(cancellationToken);

                Logger.LogInformation("Updated permissions for user {UserId}: assigned {PermissionCount} permissions",
                    userSnapshot.Id, newPermissions.Count);
            }
        }
        else
        {
            // If no permissions specified, clear existing permissions
            if (originalUser.Permissions.Any())
            {
                Logger.LogDebug("Clearing existing permissions for user {UserId}", userSnapshot.Id);

                // Register rollback for permission clearing
                var originalPermissionIds = originalUser.Permissions.Select(p => p.Id).ToList();
                rollbackContext.RegisterRollbackAction(
                    async (ct) =>
                    {
                        Logger.LogInformation("Rolling back permission clearing for user ID {UserId}", originalUser.Id);

                        // Use a fresh context to avoid tracking issues during rollback
                        await using var rollbackContext = new ApplicationDbContext(
                            new DbContextOptionsBuilder<ApplicationDbContext>()
                                .UseNpgsql(Context.Database.GetConnectionString())
                                .Options);

                        var userToRestore = await rollbackContext.Users
                            .Include(u => u.Permissions)
                            .SingleOrDefaultAsync(u => u.Id == originalUser.Id, ct);

                        if (userToRestore != null && originalPermissionIds.Any())
                        {
                            var originalPermissions = await rollbackContext.Permissions
                                .Where(p => originalPermissionIds.Contains(p.Id))
                                .ToListAsync(ct);

                            foreach (var permission in originalPermissions)
                            {
                                userToRestore.Permissions.Add(permission);
                            }

                            await rollbackContext.SaveChangesAsync(ct);
                        }

                        Logger.LogInformation("Successfully rolled back permission clearing");
                    },
                    $"Restore cleared permissions for user {userSnapshot.Email} (ID: {userSnapshot.Id})",
                    priority: 5
                );

                // Clear permissions using EF Core
                var trackedUser = await ((ApplicationDbContext)Context).Users
                    .Include(u => u.Permissions)
                    .SingleOrDefaultAsync(u => u.Id == userSnapshot.Id, cancellationToken);

                if (trackedUser != null)
                {
                    trackedUser.Permissions.Clear();
                    await Context.SaveChangesAsync(cancellationToken);
                    Logger.LogInformation("Successfully cleared permissions for user {UserId}", userSnapshot.Id);
                }
            }
        }

        // Step 6: Return the updated user
        // Fetch the updated user with all its relationships using AsNoTracking for the response
        var updatedUser = await ((ApplicationDbContext)Context).Users
            .Include(u => u.Permissions)
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.Id == userSnapshot.Id, cancellationToken);

        if (updatedUser == null)
        {
            Logger.LogWarning("Could not fetch updated user {UserId}", userSnapshot.Id);
            return Response<UserDto>.Fail("Failed to fetch updated user.");
        }

        Logger.LogInformation("User update completed successfully for user {Email} (ID: {UserId})",
            updatedUser.Email, updatedUser.Id);

        var userDto = userMapper.ApplicationUserToUserDto(updatedUser);

        // Get roles separately as they're managed by Identity
        var userRoles = await userManager.GetRolesAsync(updatedUser);
        userDto.Roles = userRoles.Select(r => new RoleDto { Name = r }).ToList();

        return Response<UserDto>.Success(userDto, "User updated successfully.");
    }
}
