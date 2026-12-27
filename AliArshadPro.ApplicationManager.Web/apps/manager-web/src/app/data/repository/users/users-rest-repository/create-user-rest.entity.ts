export interface CreateUserRestRequest {
  firstName?: string;
  lastName?: string;
  displayName: string;
  userName: string;
  password: string;
  email: string;
  phoneNumber: string;
  tenantSubscriptionId?: string | null;
  rolesId: string[];
  permissionIds: string[];
}
