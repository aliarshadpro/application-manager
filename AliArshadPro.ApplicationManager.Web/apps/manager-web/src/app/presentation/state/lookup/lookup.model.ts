import { GroupedPermissionsLookup, Lookup } from '../../../core/domain/models';
import { GroupedServicesLookup } from '../../../core/domain/models/grouped-services-lookup';

export interface LookupStateModel {
  tenants: Lookup[];
  roles: Lookup[];
  permissions: Lookup[];
  applications: Lookup[];
  services: Lookup[];
  subscriptionPlans: Lookup[];
  tenantSubscriptions: Lookup[];
  groupedPermissions: GroupedPermissionsLookup[];
  groupedServices: GroupedServicesLookup[];
  shouldIncludeManager: boolean;
  loading: boolean;
  error: string | Error | null;
}

export const defaultLookupState: LookupStateModel = {
  tenants: [],
  roles: [],
  permissions: [],
  applications: [],
  services: [],
  subscriptionPlans: [],
  tenantSubscriptions: [],
  groupedPermissions: [],
  groupedServices: [],
  shouldIncludeManager: false,
  loading: false,
  error: null,
};
