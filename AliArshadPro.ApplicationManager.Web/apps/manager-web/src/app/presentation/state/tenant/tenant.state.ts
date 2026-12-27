import { inject, Injectable } from '@angular/core';
import { Action, Selector, State, StateContext } from '@ngxs/store';
import { defaultTenantState, TenantStateModel } from './tenant.model';
import { BasePage, Tenant } from '../../../core/domain/models';
import {
  CreateTenant,
  DeleteTenant,
  GetTenant,
  GetTenants,
  SetCurrentTenant,
  SetOperationSuccess,
  SetSelectedTenant,
  UpdateTenant,
} from './tenant.actions';
import { OperationType } from '../operation-type';
import {
  CreateTenantUseCase,
  DeleteTenantUseCase,
  GetTenantsUseCase,
  GetTenantUseCase,
  UpdateTenantUseCase,
} from '../../../core/usecases/tenants';

@State<TenantStateModel>({
  name: 'tenants',
  defaults: defaultTenantState,
})
@Injectable()
export class TenantState {
  private readonly getTenantsUseCase: GetTenantsUseCase =
    inject(GetTenantsUseCase);
  private readonly getTenantUseCase: GetTenantUseCase =
    inject(GetTenantUseCase);
  private readonly createTenantUseCase: CreateTenantUseCase =
    inject(CreateTenantUseCase);
  private readonly updateTenantUseCase: UpdateTenantUseCase =
    inject(UpdateTenantUseCase);
  private readonly deleteTenantUseCase: DeleteTenantUseCase =
    inject(DeleteTenantUseCase);

  // Define selectors and actions here as needed

  @Selector()
  static tenants(state: TenantStateModel): BasePage<Tenant> | null {
    return state.tenants;
  }

  @Selector()
  static selectedTenant(state: TenantStateModel): Tenant | null {
    return state.selectedTenant;
  }

  @Selector()
  static currentTenant(state: TenantStateModel): Tenant | null {
    return state.currentTenant;
  }

  @Selector()
  static operationSuccess(state: TenantStateModel): boolean | null {
    return state.operationSuccess;
  }

  @Selector()
  static operationType(state: TenantStateModel): OperationType | null {
    return state.operationType;
  }

  @Selector()
  static operationId(state: TenantStateModel): number {
    return state.operationId;
  }

  @Selector()
  static error(state: TenantStateModel): string | Error | null {
    return state.error;
  }

  @Selector()
  static loading(state: TenantStateModel): boolean {
    return state.loading;
  }

  @Action(SetSelectedTenant)
  setSelectedTenant(
    ctx: StateContext<TenantStateModel>,
    action: SetSelectedTenant
  ) {
    ctx.patchState({
      selectedTenant: action.payload,
    });
  }

  @Action(SetCurrentTenant)
  setCurrentTenant(
    ctx: StateContext<TenantStateModel>,
    action: SetCurrentTenant
  ) {
    ctx.patchState({
      currentTenant: action.payload,
    });
  }

  @Action(SetOperationSuccess)
  setOperationSuccess(
    ctx: StateContext<TenantStateModel>,
    action: SetOperationSuccess
  ) {
    ctx.patchState({
      operationSuccess: action.payload,
    });
  }

  @Action(GetTenants)
  getTenants(ctx: StateContext<TenantStateModel>, action: GetTenants) {
    ctx.patchState({
      loading: true,
      error: null,
    });

    return this.getTenantsUseCase.execute(action.payload).subscribe({
      next: (response) => {
        ctx.patchState({
          tenants: response,
          loading: false,
          error: null,
        });
      },
      error: (error) => {
        ctx.patchState({
          tenants: null,
          loading: false,
          error: error,
        });
      },
    });
  }

  @Action(GetTenant)
  getTenant(ctx: StateContext<TenantStateModel>, action: GetTenant) {
    ctx.patchState({
      loading: true,
      error: null,
    });

    return this.getTenantUseCase.execute(action.payload).subscribe({
      next: (tenant) => {
        ctx.dispatch(new SetSelectedTenant(tenant));
        ctx.patchState({
          loading: false,
          error: null,
        });
      },
      error: (error) => {
        ctx.patchState({
          loading: false,
          error: error,
        });
      },
    });
  }

  @Action(CreateTenant)
  createTenant(ctx: StateContext<TenantStateModel>, action: CreateTenant) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Create,
    });

    return this.createTenantUseCase.execute(action.payload).subscribe({
      next: () => {
        const currentState = ctx.getState();
        ctx.patchState({
          operationSuccess: true,
          loading: false,
          error: null,
          operationId: currentState.operationId + 1,
        });
      },
      error: (error) => {
        const currentState = ctx.getState();
        ctx.patchState({
          operationSuccess: false,
          loading: false,
          error: error,
          operationId: currentState.operationId + 1,
        });
      },
    });
  }

  @Action(UpdateTenant)
  updateTenant(ctx: StateContext<TenantStateModel>, action: UpdateTenant) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Update,
    });

    return this.updateTenantUseCase.execute(action.payload).subscribe({
      next: (tenant) => {
        ctx.dispatch(new SetSelectedTenant(tenant));
        const currentState = ctx.getState();
        ctx.patchState({
          operationSuccess: true,
          loading: false,
          error: null,
          operationId: currentState.operationId + 1,
        });
      },
      error: (error) => {
        const currentState = ctx.getState();
        ctx.patchState({
          operationSuccess: false,
          loading: false,
          error: error,
          operationId: currentState.operationId + 1,
        });
      },
    });
  }

  @Action(DeleteTenant)
  deleteTenant(ctx: StateContext<TenantStateModel>, action: DeleteTenant) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Delete,
    });

    return this.deleteTenantUseCase.execute(action.payload).subscribe({
      next: () => {
        const currentState = ctx.getState();
        ctx.patchState({
          operationSuccess: true,
          loading: false,
          error: null,
          operationId: currentState.operationId + 1,
        });
      },
      error: (error) => {
        const currentState = ctx.getState();
        ctx.patchState({
          operationSuccess: false,
          loading: false,
          error: error,
          operationId: currentState.operationId + 1,
        });
      },
    });
  }
}
