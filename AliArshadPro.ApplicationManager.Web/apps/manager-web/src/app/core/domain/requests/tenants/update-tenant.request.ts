import { CreateTenantRequest } from './create-tenant.request';

export interface UpdateTenantRequest extends CreateTenantRequest {
  id: string;
}
