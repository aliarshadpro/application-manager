export interface GroupedServicesLookup {
  applicationId: string;
  applicationName: string;
  applicationIsActive: boolean;
  applicationCreatedDate: Date;
  services: ServiceLookup[];
}

export interface ServiceLookup {
  id: string;
  name: string;
  isActive: boolean;
  createdDate: Date;
  createdBy?: string;
  permissionsCount: number;
  subscriptionPlansCount: number;
}