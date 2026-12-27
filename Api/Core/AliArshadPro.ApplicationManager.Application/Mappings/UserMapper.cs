using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Application.Mappings;

[Mapper(UseDeepCloning = true)]

public partial class UserMapper
{
    [UseMapper]
    private readonly PermissionMapper _permissionMapper = new();

    [UseMapper]
    private readonly RoleMapper _roleMapper = new();

    [MapperIgnoreSource(nameof(ApplicationUser.Tenant))]
    [MapperIgnoreSource(nameof(ApplicationUser.TenantSubscription))]
    [MapperIgnoreSource(nameof(ApplicationUser.CreatedDate))]
    [MapperIgnoreSource(nameof(ApplicationUser.CreatedBy))]
    [MapperIgnoreSource(nameof(ApplicationUser.ModifiedDate))]
    [MapperIgnoreSource(nameof(ApplicationUser.ModifiedBy))]
    [MapperIgnoreSource(nameof(ApplicationUser.NormalizedUserName))]
    [MapperIgnoreSource(nameof(ApplicationUser.NormalizedEmail))]
    [MapperIgnoreSource(nameof(ApplicationUser.PasswordHash))]
    [MapperIgnoreSource(nameof(ApplicationUser.SecurityStamp))]
    [MapperIgnoreSource(nameof(ApplicationUser.ConcurrencyStamp))]
    [MapperIgnoreTarget(nameof(UserDto.CreatedAt))]
    [MapperIgnoreTarget(nameof(UserDto.UpdatedAt))]
    [MapperIgnoreTarget(nameof(UserDto.ProfilePicture))]
    [MapperIgnoreTarget(nameof(UserDto.LastPasswordChangeDate))]
    [MapperIgnoreTarget(nameof(UserDto.Roles))]
    public partial UserDto ApplicationUserToUserDto(ApplicationUser user);

    [MapProperty(nameof(ApplicationUser.UserName), nameof(CurrentUserDto.Username))]
    [MapProperty(nameof(ApplicationUser.CreatedDate), nameof(CurrentUserDto.DateJoined))]
    [MapperIgnoreSource(nameof(ApplicationUser.Tenant))]
    [MapperIgnoreSource(nameof(ApplicationUser.TenantSubscription))]
    [MapperIgnoreSource(nameof(ApplicationUser.CreatedBy))]
    [MapperIgnoreSource(nameof(ApplicationUser.ModifiedDate))]
    [MapperIgnoreSource(nameof(ApplicationUser.ModifiedBy))]
    [MapperIgnoreSource(nameof(ApplicationUser.IsActive))]
    [MapperIgnoreSource(nameof(ApplicationUser.IsDeleted))]
    [MapperIgnoreSource(nameof(ApplicationUser.NormalizedUserName))]
    [MapperIgnoreSource(nameof(ApplicationUser.NormalizedEmail))]
    [MapperIgnoreSource(nameof(ApplicationUser.PasswordHash))]
    [MapperIgnoreSource(nameof(ApplicationUser.SecurityStamp))]
    [MapperIgnoreSource(nameof(ApplicationUser.ConcurrencyStamp))]
    [MapperIgnoreSource(nameof(ApplicationUser.Permissions))]
    [MapperIgnoreSource(nameof(ApplicationUser.PhoneNumberConfirmed))]
    [MapperIgnoreTarget(nameof(CurrentUserDto.Tenant))]
    [MapperIgnoreTarget(nameof(CurrentUserDto.TenantSubscription))]
    [MapperIgnoreTarget(nameof(CurrentUserDto.SubscriptionPlan))]
    [MapperIgnoreTarget(nameof(CurrentUserDto.Roles))]
    [MapperIgnoreTarget(nameof(CurrentUserDto.Permissions))]
    public partial CurrentUserDto ApplicationUserToCurrentUserDto(ApplicationUser user);

    [MapperIgnoreSource(nameof(CreateUserRequest.Password))]
    [MapperIgnoreSource(nameof(CreateUserRequest.RolesId))]
    [MapperIgnoreSource(nameof(CreateUserRequest.PermissionIds))]
    [MapperIgnoreTarget(nameof(ApplicationUser.Id))]
    [MapperIgnoreTarget(nameof(ApplicationUser.IsActive))]
    [MapperIgnoreTarget(nameof(ApplicationUser.IsDeleted))]
    [MapperIgnoreTarget(nameof(ApplicationUser.CreatedDate))]
    [MapperIgnoreTarget(nameof(ApplicationUser.CreatedBy))]
    [MapperIgnoreTarget(nameof(ApplicationUser.ModifiedDate))]
    [MapperIgnoreTarget(nameof(ApplicationUser.ModifiedBy))]
    [MapperIgnoreTarget(nameof(ApplicationUser.LastLogin))]
    [MapperIgnoreTarget(nameof(ApplicationUser.Tenant))]
    [MapperIgnoreTarget(nameof(ApplicationUser.TenantSubscription))]
    [MapperIgnoreTarget(nameof(ApplicationUser.Permissions))]
    [MapperIgnoreTarget(nameof(ApplicationUser.NormalizedUserName))]
    [MapperIgnoreTarget(nameof(ApplicationUser.NormalizedEmail))]
    [MapperIgnoreTarget(nameof(ApplicationUser.PasswordHash))]
    [MapperIgnoreTarget(nameof(ApplicationUser.SecurityStamp))]
    [MapperIgnoreTarget(nameof(ApplicationUser.ConcurrencyStamp))]
    [MapperIgnoreTarget(nameof(ApplicationUser.PhoneNumberConfirmed))]
    [MapperIgnoreTarget(nameof(ApplicationUser.TwoFactorEnabled))]
    [MapperIgnoreTarget(nameof(ApplicationUser.LockoutEnd))]
    [MapperIgnoreTarget(nameof(ApplicationUser.LockoutEnabled))]
    [MapperIgnoreTarget(nameof(ApplicationUser.AccessFailedCount))]
    public partial ApplicationUser CreateUserRequestToApplicationUser(CreateUserRequest request);

    [MapperIgnoreSource(nameof(UpdateUserRequest.Password))]
    [MapperIgnoreSource(nameof(UpdateUserRequest.RolesId))]
    [MapperIgnoreSource(nameof(UpdateUserRequest.PermissionIds))]
    [MapperIgnoreTarget(nameof(ApplicationUser.IsActive))]
    [MapperIgnoreTarget(nameof(ApplicationUser.IsDeleted))]
    [MapperIgnoreTarget(nameof(ApplicationUser.CreatedDate))]
    [MapperIgnoreTarget(nameof(ApplicationUser.CreatedBy))]
    [MapperIgnoreTarget(nameof(ApplicationUser.ModifiedDate))]
    [MapperIgnoreTarget(nameof(ApplicationUser.ModifiedBy))]
    [MapperIgnoreTarget(nameof(ApplicationUser.LastLogin))]
    [MapperIgnoreTarget(nameof(ApplicationUser.Tenant))]
    [MapperIgnoreTarget(nameof(ApplicationUser.TenantSubscription))]
    [MapperIgnoreTarget(nameof(ApplicationUser.Permissions))]
    [MapperIgnoreTarget(nameof(ApplicationUser.NormalizedUserName))]
    [MapperIgnoreTarget(nameof(ApplicationUser.NormalizedEmail))]
    [MapperIgnoreTarget(nameof(ApplicationUser.PasswordHash))]
    [MapperIgnoreTarget(nameof(ApplicationUser.SecurityStamp))]
    [MapperIgnoreTarget(nameof(ApplicationUser.ConcurrencyStamp))]
    [MapperIgnoreTarget(nameof(ApplicationUser.PhoneNumberConfirmed))]
    [MapperIgnoreTarget(nameof(ApplicationUser.TwoFactorEnabled))]
    [MapperIgnoreTarget(nameof(ApplicationUser.LockoutEnd))]
    [MapperIgnoreTarget(nameof(ApplicationUser.LockoutEnabled))]
    [MapperIgnoreTarget(nameof(ApplicationUser.AccessFailedCount))]
    public partial ApplicationUser UpdateUserRequestToApplicationUser(UpdateUserRequest request);

    //[UserMapping(Default = false)]
    //private ICollection<RoleDto> MapRoles(ApplicationUser source, ILoggedInUserService loggedInUserService, RoleMapper roleMapper)
    //{
    //    var roles = loggedInUserService.GetCurrentUserRolesAsync().Result;
    //    return roles.Select(roleMapper.ApplicationRoleToRoleDto)
    //        .ToList();
    //}

    //[UserMapping(Default = false)]
    //private ICollection<string> MapPermissions(ApplicationUser source, ILoggedInUserService loggedInUserService)
    //{
    //    var permissions = loggedInUserService.GetCurrentUserPermissionValuesAsync().Result;
    //    return permissions.ToList();
    //}

    //[UserMapping(Default = false)]
    //private TenantDto MapTenant(ApplicationUser source, ILoggedInUserService loggedInUserService, TenantMapper tenantMapper)
    //{
    //    var tenant = loggedInUserService.GetCurrentUserTenantAsync().Result;
    //    return tenantMapper.TenantToTenantDto(tenant);
    //}

    //[UserMapping(Default = false)]
    //private SubscriptionPlanDto? MapSubscriptionPlan(ApplicationUser source, ILoggedInUserService loggedInUserService, SubscriptionPlanMapper subscriptionPlanMapper)
    //{
    //    var subscription = loggedInUserService.GetCurrentUserSubscriptionAsync().Result;
    //    return subscription != null ? subscriptionPlanMapper.SubscriptionPlanToSubscriptionPlanDto(subscription) : null;
    //}

    //[UserMapping(Default = false)]
    //private ICollection<Permission> MapPermissions(UpdateUserRequest source, ApplicationDbContext context)
    //    => context.Permissions
    //        .AsNoTracking()
    //        .Where(per => source.PermissionIds.Contains(per.Id))
    //        .ToList();

}
