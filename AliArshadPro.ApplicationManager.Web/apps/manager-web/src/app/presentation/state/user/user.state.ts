import { Action, Selector, State, StateContext } from '@ngxs/store';
import { inject, Injectable } from '@angular/core';
import {
  CreateUser,
  DeleteUser,
  GetUser,
  GetUsers,
  SetOperationSuccess,
  SetSelectedUser,
  UpdateUser,
} from './user.actions';
import { OperationType } from '../operation-type';
import { defaultUserState, UserStateModel } from './user.model';
import {
  CreateUserUseCase,
  DeleteUserUseCase,
  GetUsersUseCase,
  GetUserUseCase,
  UpdateUserUseCase,
} from '../../../core/usecases/users';
import { catchError, of, tap } from 'rxjs';

@State<UserStateModel>({
  name: 'user',
  defaults: defaultUserState,
})
@Injectable()
export class UserState {
  private readonly getUsersUseCase = inject(GetUsersUseCase);
  private readonly getUserUseCase = inject(GetUserUseCase);
  private readonly createUserUseCase = inject(CreateUserUseCase);
  private readonly updateUserUseCase = inject(UpdateUserUseCase);
  private readonly deleteUserUseCase = inject(DeleteUserUseCase);

  @Selector()
  static users(state: UserStateModel) {
    return state.users;
  }

  @Selector()
  static selectedUser(state: UserStateModel) {
    return state.selectedUser;
  }

  @Selector()
  static operationSuccess(state: UserStateModel) {
    return state.operationSuccess;
  }

  @Selector()
  static operationType(state: UserStateModel): OperationType | null {
    return state.operationType;
  }

  @Selector()
  static operationId(state: UserStateModel): number {
    return state.operationId;
  }

  @Selector()
  static loading(state: UserStateModel) {
    return state.loading;
  }

  @Selector()
  static error(state: UserStateModel) {
    return state.error;
  }

  @Action(GetUsers)
  getUsers(ctx: StateContext<UserStateModel>, action: GetUsers) {
    ctx.patchState({ loading: true, error: null });

    return this.getUsersUseCase.execute(action.payload).pipe(
      tap((users) => {
        ctx.patchState({ users, loading: false });
      }),
      catchError((error) => {
        ctx.patchState({ error, loading: false });
        return of(error);
      })
    );
  }

  @Action(GetUser)
  getUser(ctx: StateContext<UserStateModel>, action: GetUser) {
    ctx.patchState({ loading: true, error: null });

    return this.getUserUseCase.execute(action.payload).pipe(
      tap((user) => {
        ctx.patchState({ selectedUser: user, loading: false });
      }),
      catchError((error) => {
        ctx.patchState({ error, loading: false });
        return of(error);
      })
    );
  }

  @Action(CreateUser)
  createUser(ctx: StateContext<UserStateModel>, action: CreateUser) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Create,
    });

    return this.createUserUseCase.execute(action.payload).pipe(
      tap((success) => {
        const currentState = ctx.getState();
        ctx.patchState({
          operationSuccess: success,
          loading: false,
          operationId: currentState.operationId + 1,
        });
      }),
      catchError((error) => {
        const currentState = ctx.getState();
        ctx.patchState({
          error,
          loading: false,
          operationSuccess: false,
          operationId: currentState.operationId + 1,
        });
        return of(error);
      })
    );
  }

  @Action(UpdateUser)
  updateUser(ctx: StateContext<UserStateModel>, action: UpdateUser) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Update,
    });

    return this.updateUserUseCase.execute(action.payload).pipe(
      tap((user) => {
        const currentState = ctx.getState();
        ctx.patchState({
          selectedUser: user,
          loading: false,
          operationSuccess: true,
          operationId: currentState.operationId + 1,
        });
      }),
      catchError((error) => {
        const currentState = ctx.getState();
        ctx.patchState({
          error,
          loading: false,
          operationSuccess: false,
          operationId: currentState.operationId + 1,
        });
        return of(error);
      })
    );
  }

  @Action(DeleteUser)
  deleteUser(ctx: StateContext<UserStateModel>, action: DeleteUser) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Delete,
    });

    return this.deleteUserUseCase.execute(action.payload).pipe(
      tap((success) => {
        const currentState = ctx.getState();
        ctx.patchState({
          operationSuccess: success,
          loading: false,
          operationId: currentState.operationId + 1,
        });
      }),
      catchError((error) => {
        const currentState = ctx.getState();
        ctx.patchState({
          error,
          loading: false,
          operationSuccess: false,
          operationId: currentState.operationId + 1,
        });
        return of(error);
      })
    );
  }

  @Action(SetSelectedUser)
  setSelectedUser(ctx: StateContext<UserStateModel>, action: SetSelectedUser) {
    ctx.patchState({ selectedUser: action.payload });
  }

  @Action(SetOperationSuccess)
  setOperationSuccess(
    ctx: StateContext<UserStateModel>,
    action: SetOperationSuccess
  ) {
    ctx.patchState({ operationSuccess: action.payload });
  }
}
