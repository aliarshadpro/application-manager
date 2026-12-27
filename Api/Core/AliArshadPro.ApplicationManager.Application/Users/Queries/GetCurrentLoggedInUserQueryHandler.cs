using AliArshadPro.ApplicationManager.Application.CurrentUsers;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Users.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Users.Queries;

public class GetCurrentLoggedInUserQueryHandler(ILoggedInUserService loggedInUserService, UserMapper userMapper, RoleMapper roleMapper, TenantMapper tenantMapper, Mappings.SubscriptionPlanMapper subscriptionPlanMapper, TenantSubscriptionMapper tenantSubscriptionMapper)
    : IQueryHandler<GetCurrentLoggedInUserQuery, Response<CurrentUserDto>>
{
    public async Task<Response<CurrentUserDto>> Handle(GetCurrentLoggedInUserQuery request, CancellationToken cancellationToken)
    {
        var user = await loggedInUserService.GetCurrentUserAsync();
        var roles = await loggedInUserService.GetCurrentUserRolesAsync();
        var permissions = await loggedInUserService.GetCurrentUserPermissionValuesAsync();
        var tenant = await loggedInUserService.GetCurrentUserTenantAsync();
        var tenantSubscription = await loggedInUserService.GetCurrentUserTenantSubscriptionAsync();
        var subscription = await loggedInUserService.GetCurrentUserSubscriptionAsync();

        var currentUser = userMapper.ApplicationUserToCurrentUserDto(user);
        currentUser.Roles = roles.Select(roleMapper.ApplicationRoleToRoleDto).ToHashSet();
        currentUser.Permissions = permissions.ToHashSet();
        currentUser.Tenant = tenantMapper.TenantToTenantDto(tenant);
        currentUser.TenantSubscription = tenantSubscription != null ? tenantSubscriptionMapper.TenantSubscriptionToTenantSubscriptionDto(tenantSubscription) : null;
        currentUser.SubscriptionPlan = subscription != null ? subscriptionPlanMapper.SubscriptionPlanToSubscriptionPlanDto(subscription) : null;

        return Response<CurrentUserDto>.Success(currentUser);
    }
}
