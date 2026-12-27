import { BasePagedRequest } from '../domain/requests/base';
import { BasePage, Tenant } from '../domain/models';
import { Observable } from 'rxjs';
import {
  CreateTenantRequest,
  UpdateTenantRequest,
} from '../domain/requests/tenants';

export abstract class TenantsRepository {
  abstract getTenants(request: BasePagedRequest): Observable<BasePage<Tenant>>;

  abstract getTenant(id: string): Observable<Tenant>;

  abstract createTenant(tenant: CreateTenantRequest): Observable<boolean>;

  abstract updateTenant(tenant: UpdateTenantRequest): Observable<Tenant>;

  abstract deleteTenant(id: string): Observable<boolean>;
}
