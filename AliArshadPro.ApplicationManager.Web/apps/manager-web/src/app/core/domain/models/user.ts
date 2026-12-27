import { BaseEntity } from './base-entity';
import { Role } from './role';
import { Permission } from './permission';
import { SubscriptionPlan } from './subscriptionPlan';

export class BaseUser extends BaseEntity {
  firstName: string;
  lastName: string;
  displayName: string;
  tenantId: string;
  tenant: string;
  tenantSubscriptionId: string | null;
  subscriptionPlan: SubscriptionPlan | null;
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
  roles: Role[];

  constructor() {
    super();
    this.firstName = '';
    this.lastName = '';
    this.displayName = '';
    this.tenantId = '';
    this.tenant = '';
    this.tenantSubscriptionId = null;
    this.subscriptionPlan = null;
    this.lastLogin = new Date();
    this.userName = '';
    this.email = '';
    this.phoneNumber = '';
    this.profilePicture = '';
    this.createdAt = new Date();
    this.updatedAt = new Date();
    this.lastPasswordChangeDate = new Date();
    this.emailConfirmed = false;
    this.phoneNumberConfirmed = false;
    this.twoFactorEnabled = false;
    this.lockoutEnd = new Date();
    this.lockoutEnabled = false;
    this.accessFailedCount = 0;
    this.roles = [];
  }
}

export class User extends BaseUser {
  permissions: Permission[] | null;

  constructor() {
    super();
    this.permissions = null;
  }
}
