import { inject, Injectable } from '@angular/core';
import { Action, Selector, State, StateContext } from '@ngxs/store';
import { defaultRoleState, RoleStateModel } from './role.model';
import { BasePage, Role } from '../../../core/domain/models';
import {
  CreateRole,
  DeleteRole,
  GetRole,
  GetRoles,
  SetOperationSuccess,
  SetSelectedRole,
  UpdateRole,
} from './role.actions';
import { OperationType } from '../operation-type';
import {
  CreateRoleUseCase,
  DeleteRoleUseCase,
  GetRolesUseCase,
  GetRoleUseCase,
  UpdateRoleUseCase,
} from '../../../core/usecases/roles';

@State<RoleStateModel>({
  name: 'roles',
  defaults: defaultRoleState,
})
@Injectable()
export class RoleState {
  private readonly getRolesUseCase: GetRolesUseCase = inject(GetRolesUseCase);
  private readonly getRoleUseCase: GetRoleUseCase = inject(GetRoleUseCase);
  private readonly createRoleUseCase: CreateRoleUseCase =
    inject(CreateRoleUseCase);
  private readonly updateRoleUseCase: UpdateRoleUseCase =
    inject(UpdateRoleUseCase);
  private readonly deleteRoleUseCase: DeleteRoleUseCase =
    inject(DeleteRoleUseCase);

  // Define selectors and actions here as needed

  @Selector()
  static roles(state: RoleStateModel): BasePage<Role> | null {
    return state.roles;
  }

  @Selector()
  static selectedRole(state: RoleStateModel): Role | null {
    return state.selectedRole;
  }

  @Selector()
  static operationSuccess(state: RoleStateModel): boolean | null {
    return state.operationSuccess;
  }

  @Selector()
  static operationType(state: RoleStateModel): OperationType | null {
    return state.operationType;
  }

  @Selector()
  static operationId(state: RoleStateModel): number {
    return state.operationId;
  }

  @Selector()
  static error(state: RoleStateModel): string | Error | null {
    return state.error;
  }

  @Selector()
  static loading(state: RoleStateModel): boolean {
    return state.loading;
  }

  @Action(SetSelectedRole)
  setSelectedRole(ctx: StateContext<RoleStateModel>, action: SetSelectedRole) {
    ctx.patchState({
      selectedRole: action.payload,
    });
  }

  @Action(SetOperationSuccess)
  setOperationSuccess(
    ctx: StateContext<RoleStateModel>,
    action: SetOperationSuccess
  ) {
    ctx.patchState({
      operationSuccess: action.payload,
    });
  }

  @Action(GetRoles)
  getRoles(ctx: StateContext<RoleStateModel>, action: GetRoles) {
    ctx.patchState({
      loading: true,
      error: null,
    });

    return this.getRolesUseCase.execute(action.payload).subscribe({
      next: (response) => {
        ctx.patchState({
          roles: response,
          loading: false,
          error: null,
        });
      },
      error: (error) => {
        ctx.patchState({
          roles: null,
          loading: false,
          error: error,
        });
      },
    });
  }

  @Action(GetRole)
  getRole(ctx: StateContext<RoleStateModel>, action: GetRole) {
    ctx.patchState({
      loading: true,
      error: null,
    });

    return this.getRoleUseCase.execute(action.payload).subscribe({
      next: (role) => {
        ctx.dispatch(new SetSelectedRole(role));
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

  @Action(CreateRole)
  createRole(ctx: StateContext<RoleStateModel>, action: CreateRole) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Create,
    });

    return this.createRoleUseCase.execute(action.payload).subscribe({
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

  @Action(UpdateRole)
  updateRole(ctx: StateContext<RoleStateModel>, action: UpdateRole) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Update,
    });

    return this.updateRoleUseCase.execute(action.payload).subscribe({
      next: (role) => {
        ctx.dispatch(new SetSelectedRole(role));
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

  @Action(DeleteRole)
  deleteRole(ctx: StateContext<RoleStateModel>, action: DeleteRole) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Delete,
    });

    return this.deleteRoleUseCase.execute(action.payload).subscribe({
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
