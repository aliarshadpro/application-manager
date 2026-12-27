import { inject, Injectable } from '@angular/core';
import { Action, Selector, State, StateContext } from '@ngxs/store';
import {
  defaultTenantSubscriptionState,
  TenantSubscriptionStateModel,
} from './tenant-subscription.model';
import { BasePage, TenantSubscription } from '../../../core/domain/models';
import {
  CreateTenantSubscription,
  DeleteTenantSubscription,
  GetTenantSubscription,
  GetTenantSubscriptions,
  SetOperationSuccess,
  SetSelectedTenantSubscription,
  UpdateTenantSubscription,
} from './tenant-subscription.actions';
import { OperationType } from '../operation-type';
import {
  CreateTenantSubscriptionUseCase,
  DeleteTenantSubscriptionUseCase,
  GetTenantSubscriptionUseCase,
  GetTenantSubscriptionsUseCase,
  UpdateTenantSubscriptionUseCase,
} from '../../../core/usecases/tenant-subscriptions';

@State<TenantSubscriptionStateModel>({
  name: 'tenantSubscriptions',
  defaults: defaultTenantSubscriptionState,
})
@Injectable()
export class TenantSubscriptionState {
  private readonly getTenantSubscriptionsUseCase: GetTenantSubscriptionsUseCase =
    inject(GetTenantSubscriptionsUseCase);
  private readonly getTenantSubscriptionUseCase: GetTenantSubscriptionUseCase =
    inject(GetTenantSubscriptionUseCase);
  private readonly createTenantSubscriptionUseCase: CreateTenantSubscriptionUseCase =
    inject(CreateTenantSubscriptionUseCase);
  private readonly updateTenantSubscriptionUseCase: UpdateTenantSubscriptionUseCase =
    inject(UpdateTenantSubscriptionUseCase);
  private readonly deleteTenantSubscriptionUseCase: DeleteTenantSubscriptionUseCase =
    inject(DeleteTenantSubscriptionUseCase);

  @Selector()
  static tenantSubscriptions(
    state: TenantSubscriptionStateModel
  ): BasePage<TenantSubscription> | null {
    return state.tenantSubscriptions;
  }

  @Selector()
  static selectedTenantSubscription(
    state: TenantSubscriptionStateModel
  ): TenantSubscription | null {
    return state.selectedTenantSubscription;
  }

  @Selector()
  static operationSuccess(state: TenantSubscriptionStateModel): boolean | null {
    return state.operationSuccess;
  }

  @Selector()
  static operationType(
    state: TenantSubscriptionStateModel
  ): OperationType | null {
    return state.operationType;
  }

  @Selector()
  static operationId(state: TenantSubscriptionStateModel): number {
    return state.operationId;
  }

  @Selector()
  static error(state: TenantSubscriptionStateModel): string | Error | null {
    return state.error;
  }

  @Selector()
  static loading(state: TenantSubscriptionStateModel): boolean {
    return state.loading;
  }

  @Action(SetSelectedTenantSubscription)
  setSelectedTenantSubscription(
    ctx: StateContext<TenantSubscriptionStateModel>,
    action: SetSelectedTenantSubscription
  ) {
    ctx.patchState({ selectedTenantSubscription: action.payload });
  }

  @Action(SetOperationSuccess)
  setOperationSuccess(
    ctx: StateContext<TenantSubscriptionStateModel>,
    action: SetOperationSuccess
  ) {
    ctx.patchState({ operationSuccess: action.payload });
  }

  @Action(GetTenantSubscriptions)
  getTenantSubscriptions(
    ctx: StateContext<TenantSubscriptionStateModel>,
    action: GetTenantSubscriptions
  ) {
    ctx.patchState({ loading: true, error: null });

    return this.getTenantSubscriptionsUseCase.execute(action.payload).subscribe({
      next: (response) => {
        ctx.patchState({
          tenantSubscriptions: response,
          loading: false,
          error: null,
        });
      },
      error: (error) => {
        ctx.patchState({
          tenantSubscriptions: null,
          loading: false,
          error,
        });
      },
    });
  }

  @Action(GetTenantSubscription)
  getTenantSubscription(
    ctx: StateContext<TenantSubscriptionStateModel>,
    action: GetTenantSubscription
  ) {
    ctx.patchState({ loading: true, error: null });

    return this.getTenantSubscriptionUseCase.execute(action.payload).subscribe({
      next: (tenantSubscription) => {
        ctx.dispatch(new SetSelectedTenantSubscription(tenantSubscription));
        ctx.patchState({ loading: false, error: null });
      },
      error: (error) => {
        ctx.patchState({ loading: false, error });
      },
    });
  }

  @Action(CreateTenantSubscription)
  createTenantSubscription(
    ctx: StateContext<TenantSubscriptionStateModel>,
    action: CreateTenantSubscription
  ) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Create,
    });

    return this.createTenantSubscriptionUseCase.execute(action.payload).subscribe({
      next: (tenantSubscription) => {
        ctx.dispatch(new SetSelectedTenantSubscription(tenantSubscription));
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
          error,
          operationId: currentState.operationId + 1,
        });
      },
    });
  }

  @Action(UpdateTenantSubscription)
  updateTenantSubscription(
    ctx: StateContext<TenantSubscriptionStateModel>,
    action: UpdateTenantSubscription
  ) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Update,
    });

    return this.updateTenantSubscriptionUseCase.execute(action.payload).subscribe({
      next: (tenantSubscription) => {
        ctx.dispatch(new SetSelectedTenantSubscription(tenantSubscription));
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
          error,
          operationId: currentState.operationId + 1,
        });
      },
    });
  }

  @Action(DeleteTenantSubscription)
  deleteTenantSubscription(
    ctx: StateContext<TenantSubscriptionStateModel>,
    action: DeleteTenantSubscription
  ) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Delete,
    });

    return this.deleteTenantSubscriptionUseCase.execute(action.payload).subscribe({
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
          error,
          operationId: currentState.operationId + 1,
        });
      },
    });
  }
}

