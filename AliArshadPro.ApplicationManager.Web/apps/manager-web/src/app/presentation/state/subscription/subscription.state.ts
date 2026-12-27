import { inject, Injectable } from '@angular/core';
import { Action, Selector, State, StateContext } from '@ngxs/store';
import {
  defaultSubscriptionState,
  SubscriptionStateModel,
} from './subscription.model';
import { BasePage, SubscriptionPlan } from '../../../core/domain/models';
import {
  CreateSubscription,
  DeleteSubscription,
  GetSubscription,
  GetSubscriptions,
  SetOperationSuccess,
  SetSelectedSubscription,
  UpdateSubscription,
} from './subscription.actions';
import { OperationType } from '../operation-type';
import {
  CreateSubscriptionUseCase,
  DeleteSubscriptionUseCase,
  GetSubscriptionsUseCase,
  GetSubscriptionUseCase,
  UpdateSubscriptionUseCase,
} from '../../../core/usecases/subscriptions';

@State<SubscriptionStateModel>({
  name: 'subscriptions',
  defaults: defaultSubscriptionState,
})
@Injectable()
export class SubscriptionState {
  private readonly getSubscriptionsUseCase: GetSubscriptionsUseCase = inject(
    GetSubscriptionsUseCase
  );
  private readonly getSubscriptionUseCase: GetSubscriptionUseCase = inject(
    GetSubscriptionUseCase
  );
  private readonly createSubscriptionUseCase: CreateSubscriptionUseCase =
    inject(CreateSubscriptionUseCase);
  private readonly updateSubscriptionUseCase: UpdateSubscriptionUseCase =
    inject(UpdateSubscriptionUseCase);
  private readonly deleteSubscriptionUseCase: DeleteSubscriptionUseCase =
    inject(DeleteSubscriptionUseCase);

  @Selector()
  static subscriptions(
    state: SubscriptionStateModel
  ): BasePage<SubscriptionPlan> | null {
    return state.subscriptions;
  }

  @Selector()
  static selectedSubscription(
    state: SubscriptionStateModel
  ): SubscriptionPlan | null {
    return state.selectedSubscription;
  }

  @Selector()
  static operationSuccess(state: SubscriptionStateModel): boolean | null {
    return state.operationSuccess;
  }

  @Selector()
  static operationType(state: SubscriptionStateModel): OperationType | null {
    return state.operationType;
  }

  @Selector()
  static operationId(state: SubscriptionStateModel): number {
    return state.operationId;
  }

  @Selector()
  static error(state: SubscriptionStateModel): string | Error | null {
    return state.error;
  }

  @Selector()
  static loading(state: SubscriptionStateModel): boolean {
    return state.loading;
  }

  @Action(SetSelectedSubscription)
  setSelectedSubscription(
    ctx: StateContext<SubscriptionStateModel>,
    action: SetSelectedSubscription
  ) {
    ctx.patchState({
      selectedSubscription: action.payload,
    });
  }

  @Action(SetOperationSuccess)
  setOperationSuccess(
    ctx: StateContext<SubscriptionStateModel>,
    action: SetOperationSuccess
  ) {
    ctx.patchState({
      operationSuccess: action.payload,
    });
  }

  @Action(GetSubscriptions)
  getSubscriptions(
    ctx: StateContext<SubscriptionStateModel>,
    action: GetSubscriptions
  ) {
    ctx.patchState({
      loading: true,
      error: null,
    });

    return this.getSubscriptionsUseCase.execute(action.payload).subscribe({
      next: (response) => {
        ctx.patchState({
          subscriptions: response,
          loading: false,
          error: null,
        });
      },
      error: (error) => {
        ctx.patchState({
          subscriptions: null,
          loading: false,
          error: error,
        });
      },
    });
  }

  @Action(GetSubscription)
  getSubscription(
    ctx: StateContext<SubscriptionStateModel>,
    action: GetSubscription
  ) {
    ctx.patchState({
      loading: true,
      error: null,
    });

    return this.getSubscriptionUseCase.execute(action.payload).subscribe({
      next: (subscription) => {
        ctx.dispatch(new SetSelectedSubscription(subscription));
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

  @Action(CreateSubscription)
  createSubscription(
    ctx: StateContext<SubscriptionStateModel>,
    action: CreateSubscription
  ) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Create,
    });

    return this.createSubscriptionUseCase.execute(action.payload).subscribe({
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

  @Action(UpdateSubscription)
  updateSubscription(
    ctx: StateContext<SubscriptionStateModel>,
    action: UpdateSubscription
  ) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Update,
    });

    return this.updateSubscriptionUseCase.execute(action.payload).subscribe({
      next: (subscription) => {
        ctx.dispatch(new SetSelectedSubscription(subscription));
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

  @Action(DeleteSubscription)
  deleteSubscription(
    ctx: StateContext<SubscriptionStateModel>,
    action: DeleteSubscription
  ) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Delete,
    });

    return this.deleteSubscriptionUseCase.execute(action.payload).subscribe({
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
