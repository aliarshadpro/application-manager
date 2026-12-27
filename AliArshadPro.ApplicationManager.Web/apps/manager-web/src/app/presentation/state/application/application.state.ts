import { inject, Injectable } from '@angular/core';
import { Action, Selector, State, StateContext } from '@ngxs/store';
import {
  ApplicationStateModel,
  defaultApplicationState,
} from './application.model';
import { Application, BasePage } from '../../../core/domain/models';
import {
  CreateApplication,
  DeleteApplication,
  GetApplication,
  GetApplications,
  SetOperationSuccess,
  SetSelectedApplication,
  UpdateApplication,
} from './application.actions';
import { OperationType } from '../operation-type';
import {
  CreateApplicationUseCase,
  DeleteApplicationUseCase,
  GetApplicationsUseCase,
  GetApplicationUseCase,
  UpdateApplicationUseCase,
} from '../../../core/usecases/applications';

@State<ApplicationStateModel>({
  name: 'applications',
  defaults: defaultApplicationState,
})
@Injectable()
export class ApplicationState {
  private readonly getApplicationsUseCase: GetApplicationsUseCase = inject(
    GetApplicationsUseCase
  );
  private readonly getApplicationUseCase: GetApplicationUseCase = inject(
    GetApplicationUseCase
  );
  private readonly createApplicationUseCase: CreateApplicationUseCase = inject(
    CreateApplicationUseCase
  );
  private readonly updateApplicationUseCase: UpdateApplicationUseCase = inject(
    UpdateApplicationUseCase
  );
  private readonly deleteApplicationUseCase: DeleteApplicationUseCase = inject(
    DeleteApplicationUseCase
  );

  @Selector()
  static applications(
    state: ApplicationStateModel
  ): BasePage<Application> | null {
    return state.applications;
  }

  @Selector()
  static selectedApplication(state: ApplicationStateModel): Application | null {
    return state.selectedApplication;
  }

  @Selector()
  static operationSuccess(state: ApplicationStateModel): boolean | null {
    return state.operationSuccess;
  }

  @Selector()
  static operationType(state: ApplicationStateModel): OperationType | null {
    return state.operationType;
  }

  @Selector()
  static operationId(state: ApplicationStateModel): number {
    return state.operationId;
  }

  @Selector()
  static error(state: ApplicationStateModel): string | Error | null {
    return state.error;
  }

  @Selector()
  static loading(state: ApplicationStateModel): boolean {
    return state.loading;
  }

  @Action(SetSelectedApplication)
  setSelectedApplication(
    ctx: StateContext<ApplicationStateModel>,
    action: SetSelectedApplication
  ) {
    ctx.patchState({
      selectedApplication: action.payload,
    });
  }

  @Action(SetOperationSuccess)
  setOperationSuccess(
    ctx: StateContext<ApplicationStateModel>,
    action: SetOperationSuccess
  ) {
    ctx.patchState({
      operationSuccess: action.payload,
    });
  }

  @Action(GetApplications)
  getApplications(
    ctx: StateContext<ApplicationStateModel>,
    action: GetApplications
  ) {
    ctx.patchState({
      loading: true,
      error: null,
    });

    return this.getApplicationsUseCase.execute(action.payload).subscribe({
      next: (response) => {
        ctx.patchState({
          applications: response,
          loading: false,
          error: null,
        });
      },
      error: (error) => {
        ctx.patchState({
          applications: null,
          loading: false,
          error: error,
        });
      },
    });
  }

  @Action(GetApplication)
  getApplication(
    ctx: StateContext<ApplicationStateModel>,
    action: GetApplication
  ) {
    ctx.patchState({
      loading: true,
      error: null,
    });

    return this.getApplicationUseCase.execute(action.payload).subscribe({
      next: (application) => {
        ctx.dispatch(new SetSelectedApplication(application));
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

  @Action(CreateApplication)
  createApplication(
    ctx: StateContext<ApplicationStateModel>,
    action: CreateApplication
  ) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Create,
    });

    return this.createApplicationUseCase.execute(action.payload).subscribe({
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

  @Action(UpdateApplication)
  updateApplication(
    ctx: StateContext<ApplicationStateModel>,
    action: UpdateApplication
  ) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Update,
    });

    return this.updateApplicationUseCase.execute(action.payload).subscribe({
      next: (application) => {
        ctx.dispatch(new SetSelectedApplication(application));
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

  @Action(DeleteApplication)
  deleteApplication(
    ctx: StateContext<ApplicationStateModel>,
    action: DeleteApplication
  ) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Delete,
    });

    return this.deleteApplicationUseCase.execute(action.payload).subscribe({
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
