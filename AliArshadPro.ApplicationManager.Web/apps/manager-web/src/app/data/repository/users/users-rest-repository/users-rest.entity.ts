import { RoleRestEntity } from '../../roles/roles-rest-repository/roles-rest.entity';
import { SubscriptionRestEntity } from '../../subscriptions/subscriptions-rest-repository/subscriptions-rest.entity';
import { PermissionRestEntity } from '../../applications/applications-rest-repository/applications-rest.entity';

export interface UserBaseRestEntity {
  id: string;
  firstName: string;
  lastName: string;
  displayName: string;
  tenantId: string;
  tenant: string;
  tenantSubscriptionId: string | null;
  subscriptionPlan?: SubscriptionRestEntity | null;
  lastLogin: Date;
  userName: string;
  email: string;
  phoneNumber: string;
  profilePicture: string;
  createdAt: Date;
  updatedAt: Date;
  lastPasswordChangeDate: Date;
  emailConfirmed: boolean;
  phoneNumberConfirmed: boolean;
  twoFactorEnabled: boolean;
  lockoutEnd: Date;
  lockoutEnabled: boolean;
  accessFailedCount: number;
  roles: RoleRestEntity[];
  isDeleted: boolean;
  isActive: boolean;
  createdDate: Date;
  createdBy?: string;
  modifiedDate?: Date;
  modifiedBy?: string;
}

export interface UserRestEntity extends UserBaseRestEntity {
  permissions: PermissionRestEntity[] | null;
}

export interface CurrentUserRestEntity extends UserBaseRestEntity {
  permissions: string[];
}
