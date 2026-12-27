export interface LookupRestEntity {
  id: string;
  name: string;
  description?: string;
  isActive: boolean;
}

export interface LookupWithCodeRestEntity extends LookupRestEntity {
  code: string;
}

export interface GroupedPermissionsLookupRestEntity {
  applicationId: string;
  applicationName: string;
  services: ServicePermissionsRestEntity[];
}

export interface ServicePermissionsRestEntity {
  serviceId: string;
  serviceName: string;
  permissions: PermissionLookupRestEntity[];
}

export interface PermissionLookupRestEntity {
  id: string;
  name: string;
  value: string;
  apiEndpoint: string;
  httpVerb: number;
  isActive: boolean;
}

export interface GroupedServicesLookupRestEntity {
  applicationId: string;
  applicationName: string;
  applicationIsActive: boolean;
  applicationCreatedDate: string;
  services: ServiceLookupRestEntity[];
}

export interface ServiceLookupRestEntity {
  id: string;
  name: string;
  isActive: boolean;
  createdDate: string;
  createdBy?: string;
  permissionsCount: number;
  subscriptionPlansCount: number;
}
