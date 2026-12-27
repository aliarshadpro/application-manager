export interface GroupedPermissionsLookup {
  applicationId: string;
  applicationName: string;
  services: ServicePermissionsLookup[];
}

export interface ServicePermissionsLookup {
  serviceId: string;
  serviceName: string;
  permissions: PermissionLookup[];
}

export interface PermissionLookup {
  id: string;
  name: string;
  value: string;
  apiEndpoint: string;
  httpVerb: number;
  isActive: boolean;
}