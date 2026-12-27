export interface UpdateUserRestRequest {
  id: string;
  firstName?: string;
  lastName?: string;
  displayName: string;
  userName: string;
  email: string;
  phoneNumber: string;
  tenantSubscriptionId?: string | null;
  rolesId: string[];
  permissionIds: string[];
}
