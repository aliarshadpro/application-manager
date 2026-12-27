import {
  GetPermissionsLookupParams,
  GetRolesLookupParams,
  GetServicesLookupParams,
} from '../../../core/usecases/lookups';

export class GetTenantsLookup {
  static readonly type = '[Lookup] Get Tenants Lookup';
}

export class GetRolesLookup {
  static readonly type = '[Lookup] Get Roles Lookup';
  constructor(public payload?: GetRolesLookupParams) {}
}

export class GetPermissionsLookup {
  static readonly type = '[Lookup] Get Permissions Lookup';
  constructor(public payload?: GetPermissionsLookupParams) {}
}

export class GetApplicationsLookup {
  static readonly type = '[Lookup] Get Applications Lookup';
}

export class GetServicesLookup {
  static readonly type = '[Lookup] Get Services Lookup';
  constructor(public payload?: GetServicesLookupParams) {}
}

export class GetSubscriptionPlansLookup {
  static readonly type = '[Lookup] Get Subscription Plans Lookup';
}

export class GetTenantSubscriptionsLookup {
  static readonly type = '[Lookup] Get Tenant Subscriptions Lookup';
}

export class GetGroupedPermissionsLookup {
  static readonly type = '[Lookup] Get Grouped Permissions Lookup';

  constructor(public payload: { shouldIncludeManager: boolean }) {}
}

export class GetGroupedServicesLookup {
  static readonly type = '[Lookup] Get Grouped Services Lookup';
}

export class ClearLookups {
  static readonly type = '[Lookup] Clear Lookups';
}

export class SetShouldIncludeManager {
  static readonly type = '[Lookup] Set Should Include Manager';

  constructor(public payload: boolean) {}
}
