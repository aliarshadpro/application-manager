import { HttpVerb } from '../../../../core/domain/enums/http-verb.enum';

// Permission REST entities
export interface PermissionRestEntity {
  id: string;
  serviceId: string;
  name: string;
  value: string;
  apiEndpoint: string;
  httpVerb: HttpVerb;
  isDeleted: boolean;
  isActive: boolean;
  createdDate: Date;
  createdBy?: string;
  modifiedDate?: Date;
  modifiedBy?: string;
}

export interface CreatePermissionRestRequest {
  name: string;
  value: string;
  apiEndpoint: string;
  httpVerb: HttpVerb;
}

// Service REST entities
export interface ServiceRestEntity {
  id: string;
  applicationId: string;
  title: string;
  permissions: PermissionRestEntity[];
  subscriptionPlans: string[];
  isDeleted: boolean;
  isActive: boolean;
  createdDate: Date;
  createdBy?: string;
  modifiedDate?: Date;
  modifiedBy?: string;
}

export interface CreateServiceRestRequest {
  title: string;
  permissions: CreatePermissionRestRequest[];
}

// Application REST entities
export interface ApplicationRestEntity {
  id: string;
  title: string;
  services: ServiceRestEntity[];
  isDeleted: boolean;
  isActive: boolean;
  createdDate: Date;
  createdBy?: string;
  modifiedDate?: Date;
  modifiedBy?: string;
}

export interface CreateApplicationRestRequest {
  title: string;
  services: CreateServiceRestRequest[];
}

export interface UpdateApplicationRestRequest {
  id: string;
  title: string;
  services: CreateServiceRestRequest[];
}
