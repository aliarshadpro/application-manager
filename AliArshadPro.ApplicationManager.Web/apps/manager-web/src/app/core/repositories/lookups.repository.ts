import { Observable } from 'rxjs';
import { GroupedPermissionsLookup, Lookup } from '../domain/models';
import { GroupedServicesLookup } from '../domain/models/grouped-services-lookup';

export abstract class LookupsRepository {
  abstract getTenants(): Observable<Lookup[]>;
  abstract getRoles(tenantId?: string): Observable<Lookup[]>;
  abstract getPermissions(serviceId?: string): Observable<Lookup[]>;
  abstract getApplications(): Observable<Lookup[]>;
  abstract getServices(applicationId?: string): Observable<Lookup[]>;
  abstract getSubscriptionPlans(): Observable<Lookup[]>;
  abstract getTenantSubscriptions(): Observable<Lookup[]>;
  abstract getGroupedPermissions(
    shouldIncludeManager: boolean
  ): Observable<GroupedPermissionsLookup[]>;
  abstract getGroupedServices(): Observable<GroupedServicesLookup[]>;
}
