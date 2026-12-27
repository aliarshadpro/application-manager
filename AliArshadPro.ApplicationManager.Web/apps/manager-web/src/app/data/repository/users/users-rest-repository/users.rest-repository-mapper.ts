import { CurrentUserRestEntity, UserRestEntity } from './users-rest.entity';
import { CurrentUser, User } from '../../../../core/domain/models';
import { Mapper } from '../../../../core/base/utils/mapper';
import { SubscriptionsRestRepositoryMapper } from '../../subscriptions/subscriptions-rest-repository/subscriptions.rest-repository-mapper';
import { RolesRestRepositoryMapper } from '../../roles/roles-rest-repository/roles.rest-repository-mapper';
import { PermissionRestRepositoryMapper } from '../../applications/applications-rest-repository/applications.rest-repository-mapper';

export class UsersRestRepositoryMapper implements Mapper<UserRestEntity, User> {
  map(param: UserRestEntity): User {
    const subscriptionPlanMapper = new SubscriptionsRestRepositoryMapper();
    const rolesMapper = new RolesRestRepositoryMapper();
    const permissionsMapper = new PermissionRestRepositoryMapper();

    return {
      id: param.id,
      firstName: param.firstName,
      lastName: param.lastName,
      displayName: param.displayName,
      tenantId: param.tenantId,
      tenant: param.tenant,
      tenantSubscriptionId: param.tenantSubscriptionId,
      subscriptionPlan: param.subscriptionPlan
        ? subscriptionPlanMapper.map(param.subscriptionPlan)
        : null,
      permissions: param.permissions?.map(permissionsMapper.map) ?? null,
      lastLogin: param.lastLogin,
      userName: param.userName,
      email: param.email,
      phoneNumber: param.phoneNumber,
      profilePicture: param.profilePicture,
      createdAt: param.createdAt,
      updatedAt: param.updatedAt,
      lastPasswordChangeDate: param.lastPasswordChangeDate,
      emailConfirmed: param.emailConfirmed,
      phoneNumberConfirmed: param.phoneNumberConfirmed,
      twoFactorEnabled: param.twoFactorEnabled,
      lockoutEnd: param.lockoutEnd,
      lockoutEnabled: param.lockoutEnabled,
      accessFailedCount: param.accessFailedCount,
      roles: param.roles.map(rolesMapper.map),
      isActive: param.isActive,
      isDeleted: param.isDeleted,
      createdDate: param.createdDate,
      createdBy: param.createdBy,
      modifiedDate: param.modifiedDate,
      modifiedBy: param.modifiedBy,
    };
  }
}

export class CurrentUserRestRepositoryMapper
  implements Mapper<CurrentUserRestEntity, CurrentUser>
{
  map(param: CurrentUserRestEntity): CurrentUser {
    const subscriptionPlanMapper = new SubscriptionsRestRepositoryMapper();
    const rolesMapper = new RolesRestRepositoryMapper();

    return {
      id: param.id,
      firstName: param.firstName,
      lastName: param.lastName,
      displayName: param.displayName,
      tenantId: param.tenantId,
      tenant: param.tenant,
      tenantSubscriptionId: param.tenantSubscriptionId,
      subscriptionPlan: param.subscriptionPlan
        ? subscriptionPlanMapper.map(param.subscriptionPlan)
        : null,
      permissions: param.permissions ?? [],
      lastLogin: param.lastLogin,
      userName: param.userName,
      email: param.email,
      phoneNumber: param.phoneNumber,
      profilePicture: param.profilePicture,
      createdAt: param.createdAt,
      updatedAt: param.updatedAt,
      lastPasswordChangeDate: param.lastPasswordChangeDate,
      emailConfirmed: param.emailConfirmed,
      phoneNumberConfirmed: param.phoneNumberConfirmed,
      twoFactorEnabled: param.twoFactorEnabled,
      lockoutEnd: param.lockoutEnd,
      lockoutEnabled: param.lockoutEnabled,
      accessFailedCount: param.accessFailedCount,
      roles: param.roles.map(rolesMapper.map),
      isActive: param.isActive,
      isDeleted: param.isDeleted,
      createdDate: param.createdDate,
      createdBy: param.createdBy,
      modifiedDate: param.modifiedDate,
      modifiedBy: param.modifiedBy,
    };
  }
}
