import { inject, Injectable } from '@angular/core';
import { Action, Selector, State, StateContext } from '@ngxs/store';
import { catchError, tap } from 'rxjs/operators';
import { of } from 'rxjs';

import {
  GetApplicationsLookupUseCase,
  GetGroupedPermissionsLookupUseCase,
  GetGroupedServicesLookupUseCase,
  GetPermissionsLookupUseCase,
  GetRolesLookupUseCase,
  GetServicesLookupUseCase,
  GetSubscriptionPlansLookupUseCase,
  GetTenantSubscriptionsLookupUseCase,
  GetTenantsLookupUseCase,
} from '../../../core/usecases/lookups';

import {
  ClearLookups,
  GetApplicationsLookup,
  GetGroupedPermissionsLookup,
  GetGroupedServicesLookup,
  GetPermissionsLookup,
  GetRolesLookup,
  GetServicesLookup,
  GetSubscriptionPlansLookup,
  GetTenantSubscriptionsLookup,
  GetTenantsLookup,
  SetShouldIncludeManager,
} from './lookup.actions';

import { defaultLookupState, LookupStateModel } from './lookup.model';
import { GroupedPermissionsLookup, Lookup } from '../../../core/domain/models';
import { GroupedServicesLookup } from '../../../core/domain/models/grouped-services-lookup';

@State<LookupStateModel>({
  name: 'lookup',
  defaults: defaultLookupState,
})
@Injectable()
export class LookupState {
  private readonly getTenantsLookupUseCase = inject(GetTenantsLookupUseCase);
  private readonly getRolesLookupUseCase = inject(GetRolesLookupUseCase);
  private readonly getPermissionsLookupUseCase = inject(
    GetPermissionsLookupUseCase
  );
  private readonly getApplicationsLookupUseCase = inject(
    GetApplicationsLookupUseCase
  );
  private readonly getServicesLookupUseCase = inject(GetServicesLookupUseCase);
  private readonly getSubscriptionPlansLookupUseCase = inject(
    GetSubscriptionPlansLookupUseCase
  );
  private readonly getTenantSubscriptionsLookupUseCase = inject(
    GetTenantSubscriptionsLookupUseCase
  );
  private readonly getGroupedPermissionsLookupUseCase = inject(
    GetGroupedPermissionsLookupUseCase
  );
  private readonly getGroupedServicesLookupUseCase = inject(
    GetGroupedServicesLookupUseCase
  );

  @Selector()
  static tenants(state: LookupStateModel): Lookup[] {
    return state.tenants;
  }

  @Selector()
  static roles(state: LookupStateModel): Lookup[] {
    return state.roles;
  }

  @Selector()
  static permissions(state: LookupStateModel): Lookup[] {
    return state.permissions;
  }

  @Selector()
  static applications(state: LookupStateModel): Lookup[] {
    return state.applications;
  }

  @Selector()
  static services(state: LookupStateModel): Lookup[] {
    return state.services;
  }

  @Selector()
  static subscriptionPlans(state: LookupStateModel): Lookup[] {
    return state.subscriptionPlans;
  }

  @Selector()
  static tenantSubscriptions(state: LookupStateModel): Lookup[] {
    return state.tenantSubscriptions;
  }

  @Selector()
  static loading(state: LookupStateModel): boolean {
    return state.loading;
  }

  @Selector()
  static groupedPermissions(
    state: LookupStateModel
  ): GroupedPermissionsLookup[] {
    return state.groupedPermissions;
  }

  @Selector()
  static groupedServices(state: LookupStateModel): GroupedServicesLookup[] {
    return state.groupedServices;
  }

  @Selector()
  static error(state: LookupStateModel): string | Error | null {
    return state.error;
  }

  @Selector()
  static shouldIncludeManager(state: LookupStateModel): boolean {
    return state.shouldIncludeManager;
  }

  @Action(GetTenantsLookup)
  getTenantsLookup(ctx: StateContext<LookupStateModel>) {
    ctx.patchState({ loading: true, error: null });

    return this.getTenantsLookupUseCase.execute().pipe(
      tap((tenants: Lookup[]) => {
        ctx.patchState({ tenants, loading: false });
      }),
      catchError((error) => {
        ctx.patchState({ loading: false, error });
        return of(error);
      })
    );
  }

  @Action(GetRolesLookup)
  getRolesLookup(ctx: StateContext<LookupStateModel>, action: GetRolesLookup) {
    ctx.patchState({ loading: true, error: null });

    return this.getRolesLookupUseCase.execute(action.payload || {}).pipe(
      tap((roles: Lookup[]) => {
        ctx.patchState({ roles: roles, loading: false });
      }),
      catchError((error) => {
        ctx.patchState({ loading: false, error });
        return of(error);
      })
    );
  }

  @Action(GetPermissionsLookup)
  getPermissionsLookup(
    ctx: StateContext<LookupStateModel>,
    action: GetPermissionsLookup
  ) {
    ctx.patchState({ loading: true, error: null });

    return this.getPermissionsLookupUseCase.execute(action.payload || {}).pipe(
      tap((permissions: Lookup[]) => {
        ctx.patchState({ permissions, loading: false });
      }),
      catchError((error) => {
        ctx.patchState({ loading: false, error });
        return of(error);
      })
    );
  }

  @Action(GetApplicationsLookup)
  getApplicationsLookup(ctx: StateContext<LookupStateModel>) {
    ctx.patchState({ loading: true, error: null });

    return this.getApplicationsLookupUseCase.execute().pipe(
      tap((applications: Lookup[]) => {
        ctx.patchState({ applications, loading: false });
      }),
      catchError((error) => {
        ctx.patchState({ loading: false, error });
        return of(error);
      })
    );
  }

  @Action(GetServicesLookup)
  getServicesLookup(
    ctx: StateContext<LookupStateModel>,
    action: GetServicesLookup
  ) {
    ctx.patchState({ loading: true, error: null });

    return this.getServicesLookupUseCase.execute(action.payload || {}).pipe(
      tap((services: Lookup[]) => {
        ctx.patchState({ services, loading: false });
      }),
      catchError((error) => {
        ctx.patchState({ loading: false, error });
        return of(error);
      })
    );
  }

  @Action(GetSubscriptionPlansLookup)
  getSubscriptionPlansLookup(ctx: StateContext<LookupStateModel>) {
    ctx.patchState({ loading: true, error: null });

    return this.getSubscriptionPlansLookupUseCase.execute().pipe(
      tap((subscriptionPlans: Lookup[]) => {
        ctx.patchState({ subscriptionPlans, loading: false });
      }),
      catchError((error) => {
        ctx.patchState({ loading: false, error });
        return of(error);
      })
    );
  }

  @Action(GetTenantSubscriptionsLookup)
  getTenantSubscriptionsLookup(ctx: StateContext<LookupStateModel>) {
    ctx.patchState({ loading: true, error: null });

    return this.getTenantSubscriptionsLookupUseCase.execute().pipe(
      tap((tenantSubscriptions: Lookup[]) => {
        ctx.patchState({ tenantSubscriptions, loading: false });
      }),
      catchError((error) => {
        ctx.patchState({ loading: false, error });
        return of(error);
      })
    );
  }

  @Action(GetGroupedPermissionsLookup)
  getGroupedPermissionsLookup(
    ctx: StateContext<LookupStateModel>,
    action: GetGroupedPermissionsLookup
  ) {
    ctx.patchState({ loading: true, error: null });

    return this.getGroupedPermissionsLookupUseCase
      .execute(action.payload.shouldIncludeManager)
      .pipe(
        tap((groupedPermissions: GroupedPermissionsLookup[]) => {
          ctx.patchState({ groupedPermissions, loading: false });
        }),
        catchError((error) => {
          ctx.patchState({ loading: false, error });
          return of(error);
        })
      );
  }

  @Action(GetGroupedServicesLookup)
  getGroupedServicesLookup(ctx: StateContext<LookupStateModel>) {
    ctx.patchState({ loading: true, error: null });

    return this.getGroupedServicesLookupUseCase.execute().pipe(
      tap((groupedServices: GroupedServicesLookup[]) => {
        ctx.patchState({ groupedServices, loading: false });
      }),
      catchError((error) => {
        ctx.patchState({ loading: false, error });
        return of(error);
      })
    );
  }

  @Action(ClearLookups)
  clearLookups(ctx: StateContext<LookupStateModel>) {
    ctx.setState(defaultLookupState);
  }

  @Action(SetShouldIncludeManager)
  setShouldIncludeManager(
    ctx: StateContext<LookupStateModel>,
    action: SetShouldIncludeManager
  ) {
    ctx.patchState({ shouldIncludeManager: action.payload });
  }
}
