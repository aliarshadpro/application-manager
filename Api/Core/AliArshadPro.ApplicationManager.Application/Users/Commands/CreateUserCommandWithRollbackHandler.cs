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
/// Handler for creating users with comprehensive rollback support
/// </summary>
public class CreateUserCommandWithRollbackHandler(
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager,
    ApplicationDbContext context,
    ITenantService tenantService,
    UserMapper userMapper,
    ILogger<CreateUserCommandWithRollbackHandler> logger,
    ILoggerFactory loggerFactory) : BaseTransactionalCommandHandler<CreateUserCommandWithRollback, Response<UserDto>>(context, logger, loggerFactory)
{
    protected override async Task<Response<UserDto>> ExecuteCommandAsync(
        CreateUserCommandWithRollback request,
        IRollbackContext rollbackContext,
        CancellationToken cancellationToken)
    {
        Logger.LogInformation("Creating user {Email} for tenant {TenantId}",
            request.CreateUser.Email, tenantService.TenantId);

        TenantSubscription? tenantSubscription = null;
        if (request.CreateUser.TenantSubscriptionId.HasValue)
        {
            tenantSubscription = await ((ApplicationDbContext)Context).TenantSubscriptions
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    ts => ts.Id == request.CreateUser.TenantSubscriptionId.Value &&
                          ts.TenantId == tenantService.TenantId,
                    cancellationToken);

            if (tenantSubscription == null)
            {
                Logger.LogWarning("Tenant subscription {TenantSubscriptionId} not found for tenant {TenantId}",
                    request.CreateUser.TenantSubscriptionId, tenantService.TenantId);
                return Response<UserDto>.Fail("Selected tenant subscription was not found for this tenant.");
            }

            if (tenantSubscription.MaxSeats.HasValue)
            {
                var assignedCount = await ((ApplicationDbContext)Context).Users
                    .CountAsync(u => u.TenantSubscriptionId == tenantSubscription.Id, cancellationToken);

                if (assignedCount >= tenantSubscription.MaxSeats.Value)
                {
                    Logger.LogWarning("Tenant subscription {TenantSubscriptionId} has no remaining seats", tenantSubscription.Id);
                    return Response<UserDto>.Fail("Selected tenant subscription has no remaining seats.");
                }
            }
        }
        else
        {
            var now = DateTime.UtcNow;
            var candidates = await ((ApplicationDbContext)Context).TenantSubscriptions
                .AsNoTracking()
                .Where(ts => ts.TenantId == tenantService.TenantId &&
                             ts.IsActive &&
                             (ts.ExpiresAt == null || ts.ExpiresAt > now))
                .Select(ts => new
                {
                    Subscription = ts,
                    AssignedCount = ((ApplicationDbContext)Context).Users.Count(u => u.TenantSubscriptionId == ts.Id)
                })
                .ToListAsync(cancellationToken);

            tenantSubscription = candidates
                .Where(ts => !ts.Subscription.MaxSeats.HasValue || ts.AssignedCount < ts.Subscription.MaxSeats.Value)
                .OrderBy(ts => ts.Subscription.StartsAt)
                .ThenBy(ts => ts.Subscription.Id)
                .Select(ts => ts.Subscription)
                .FirstOrDefault();

            if (tenantSubscription != null)
            {
                Logger.LogInformation("Auto-assigned tenant subscription {TenantSubscriptionId} for user {Email}",
                    tenantSubscription.Id, request.CreateUser.Email);
            }
        }

        // Step 1: Create the user entity
        var user = userMapper.CreateUserRequestToApplicationUser(request.CreateUser);
        user.TenantId = tenantService.TenantId;
        user.TenantSubscriptionId = tenantSubscription?.Id;

        Logger.LogDebug("Creating user entity with ID {UserId}", user.Id);
        if (string.IsNullOrWhiteSpace(request.CreateUser.Password))
        {
            return Response<UserDto>.Fail("Password is required.");
        }

        var createResult = await userManager.CreateAsync(user, request.CreateUser.Password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(", ", createResult.Errors.Select(x => x.Description));
            Logger.LogWarning("Failed to create user: {Errors}", errors);
            return Response<UserDto>.Fail(errors);
        }

        // Register rollback for user creation
        rollbackContext.RegisterRollbackAction(
            async (ct) =>
            {
                Logger.LogInformation("Rolling back user creation for user ID {UserId}", user.Id);
                var userToDelete = await userManager.FindByIdAsync(user.Id.ToString());
                if (userToDelete != null)
                {
                    await userManager.DeleteAsync(userToDelete);
                    Logger.LogInformation("Successfully rolled back user creation");
                }
            },
            $"Delete created user {user.Email} (ID: {user.Id})",
            priority: 10
        );

        Logger.LogInformation("User created successfully with ID {UserId}", user.Id);

        // Step 2: Assign roles if specified
        if (request.CreateUser.RolesId?.Any() == true)
        {
            Logger.LogDebug("Assigning {RoleCount} roles to user {UserId}",
                request.CreateUser.RolesId.Count, user.Id);

            var rolesToAdd = await roleManager.Roles
                .Where(role => request.CreateUser.RolesId.Contains(role.Id))
                .Where(role => role.Name != null && role.Name != string.Empty)
                .Select(role => role.Name!)
                .ToListAsync(cancellationToken);

            var roleResult = await userManager.AddToRolesAsync(user, rolesToAdd);

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(", ", roleResult.Errors.Select(x => x.Description));
                Logger.LogWarning("Failed to assign roles to user: {Errors}", errors);
                return Response<UserDto>.Fail(errors);
            }

            // Register rollback for role assignment
            rollbackContext.RegisterRollbackAction(
                async (ct) =>
                {
                    Logger.LogInformation("Rolling back role assignment for user ID {UserId}", user.Id);
                    var userToUpdate = await userManager.FindByIdAsync(user.Id.ToString());
                    if (userToUpdate != null)
                    {
                        var currentRoles = await userManager.GetRolesAsync(userToUpdate);
                        if (currentRoles.Any())
                        {
                            await userManager.RemoveFromRolesAsync(userToUpdate, currentRoles);
                        }
                        Logger.LogInformation("Successfully rolled back role assignment");
                    }
                },
                $"Remove roles from user {user.Email} (ID: {user.Id})",
                priority: 8
            );

            Logger.LogInformation("Successfully assigned {RoleCount} roles to user {UserId}",
                request.CreateUser.RolesId.Count, user.Id);
        }

        // Step 3: Assign permissions if specified
        if (request.CreateUser.PermissionIds?.Any() == true)
        {
            Logger.LogDebug("Assigning {PermissionCount} permissions to user {UserId}",
                request.CreateUser.PermissionIds.Count, user.Id);

            var permissions = await ((ApplicationDbContext)Context).Permissions
                .Where(p => request.CreateUser.PermissionIds.Contains(p.Id))
                .ToListAsync(cancellationToken);

            if (permissions.Count != request.CreateUser.PermissionIds.Count)
            {
                var foundIds = permissions.Select(p => p.Id).ToList();
                var missingIds = request.CreateUser.PermissionIds.Except(foundIds).ToList();
                Logger.LogWarning("Some permissions not found: {MissingPermissionIds}",
                    string.Join(", ", missingIds));

                return Response<UserDto>.Fail($"Some permissions not found: {string.Join(", ", missingIds)}");
            }

            // Get fresh tracked user for permission assignment
            var trackedUser = await ((ApplicationDbContext)Context).Users
                .Include(u => u.Permissions)
                .FirstOrDefaultAsync(u => u.Id == user.Id, cancellationToken);

            if (trackedUser != null)
            {
                // Assign permissions to user
                foreach (var permission in permissions)
                {
                    trackedUser.Permissions.Add(permission);
                }

                await Context.SaveChangesAsync(cancellationToken);

                Logger.LogInformation("Successfully assigned {PermissionCount} permissions to user {UserId}",
                    permissions.Count, user.Id);
            }

            // Register rollback for permission assignment
            rollbackContext.RegisterRollbackAction(
                async (ct) =>
                {
                    Logger.LogInformation("Rolling back permission assignment for user ID {UserId}", user.Id);

                    // Use a fresh context to avoid tracking issues during rollback
                    await using var rollbackContext = new ApplicationDbContext(
                        new DbContextOptionsBuilder<ApplicationDbContext>()
                            .UseNpgsql(Context.Database.GetConnectionString())
                            .Options);

                    var userToRestore = await rollbackContext.Users
                        .Include(u => u.Permissions)
                        .FirstOrDefaultAsync(u => u.Id == user.Id, ct);

                    if (userToRestore != null)
                    {
                        // Clear all permissions for new user (should restore to empty state)
                        userToRestore.Permissions.Clear();
                        await rollbackContext.SaveChangesAsync(ct);
                        Logger.LogInformation("Successfully rolled back permission assignment");
                    }
                },
                $"Remove permissions from user {user.Email} (ID: {user.Id})",
                priority: 5
            );
        }

        // Step 4: Fetch the final user with all relationships for response
        var finalUser = await ((ApplicationDbContext)Context).Users
            .Include(u => u.Permissions)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == user.Id, cancellationToken);

        if (finalUser == null)
        {
            Logger.LogWarning("Could not fetch final user {UserId}", user.Id);
            return Response<UserDto>.Fail("Failed to fetch created user.");
        }

        Logger.LogInformation("User creation completed successfully for user {Email} (ID: {UserId})",
            finalUser.Email, finalUser.Id);

        var userDto = userMapper.ApplicationUserToUserDto(finalUser);

        // Get roles separately as they're managed by Identity
        var userRoles = await userManager.GetRolesAsync(finalUser);
        userDto.Roles = userRoles.Select(r => new RoleDto { Name = r }).ToList();

        return Response<UserDto>.Success(userDto, "User created successfully with all roles and permissions assigned.");
    }
}
