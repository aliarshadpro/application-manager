export interface TenantRestEntity {
  id: string;
  organizationName: string;
  url: string;
  configurations: Record<string, unknown> | null;
  users: unknown[];
  roles: unknown[];
  isDeleted: boolean;
  isActive: boolean;
  createdDate: Date;
  createdBy?: string;
  modifiedDate?: Date;
  modifiedBy?: string;
}
