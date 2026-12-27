import { inject, Injectable } from '@angular/core';
import { Action, Selector, State, StateContext } from '@ngxs/store';
import { ProxyCluster } from '../../../core/domain/models';
import { OperationType } from '../operation-type';
import {
  CreateClusterUseCase,
  DeleteClusterUseCase,
  GetClusterUseCase,
  ListClustersUseCase,
  UpdateClusterUseCase,
} from '../../../core/usecases/proxy';
import {
  CreateProxyCluster,
  DeleteProxyCluster,
  GetProxyCluster,
  GetProxyClusters,
  SetOperationSuccess,
  SetSelectedProxyCluster,
  UpdateProxyCluster,
} from './proxy-cluster.actions';

export interface ProxyClusterStateModel {
  clusters: ProxyCluster[];
  selected: ProxyCluster | null;
  loading: boolean;
  error: string | Error | null;
  operationSuccess: boolean | null;
  operationType: OperationType | null;
  operationId: number;
}

const defaults: ProxyClusterStateModel = {
  clusters: [],
  selected: null,
  loading: false,
  error: null,
  operationSuccess: null,
  operationType: null,
  operationId: 0,
};

@State<ProxyClusterStateModel>({
  name: 'proxyClusters',
  defaults,
})
@Injectable()
export class ProxyClusterState {
  private readonly listUseCase = inject(ListClustersUseCase);
  private readonly getUseCase = inject(GetClusterUseCase);
  private readonly createUseCase = inject(CreateClusterUseCase);
  private readonly updateUseCase = inject(UpdateClusterUseCase);
  private readonly deleteUseCase = inject(DeleteClusterUseCase);

  @Selector()
  static clusters(state: ProxyClusterStateModel): ProxyCluster[] {
    return state.clusters;
  }

  @Selector()
  static selected(state: ProxyClusterStateModel): ProxyCluster | null {
    return state.selected;
  }

  @Selector()
  static loading(state: ProxyClusterStateModel): boolean {
    return state.loading;
  }

  @Selector()
  static operationSuccess(state: ProxyClusterStateModel): boolean | null {
    return state.operationSuccess;
  }

  @Selector()
  static operationType(state: ProxyClusterStateModel): OperationType | null {
    return state.operationType;
  }

  @Selector()
  static operationId(state: ProxyClusterStateModel): number {
    return state.operationId;
  }

  @Action(SetSelectedProxyCluster)
  setSelected(
    ctx: StateContext<ProxyClusterStateModel>,
    action: SetSelectedProxyCluster
  ) {
    ctx.patchState({ selected: action.payload });
  }

  @Action(SetOperationSuccess)
  setOperationSuccess(
    ctx: StateContext<ProxyClusterStateModel>,
    action: SetOperationSuccess
  ) {
    ctx.patchState({ operationSuccess: action.payload });
  }

  @Action(GetProxyClusters)
  getClusters(ctx: StateContext<ProxyClusterStateModel>) {
    ctx.patchState({ loading: true, error: null });
    return this.listUseCase.execute().subscribe({
      next: (clusters) => ctx.patchState({ clusters, loading: false }),
      error: (error) => ctx.patchState({ loading: false, error }),
    });
  }

  @Action(GetProxyCluster)
  getCluster(
    ctx: StateContext<ProxyClusterStateModel>,
    action: GetProxyCluster
  ) {
    ctx.patchState({ loading: true, error: null });
    return this.getUseCase.execute(action.payload).subscribe({
      next: (cluster) => ctx.patchState({ selected: cluster, loading: false }),
      error: (error) => ctx.patchState({ loading: false, error }),
    });
  }

  @Action(CreateProxyCluster)
  createCluster(
    ctx: StateContext<ProxyClusterStateModel>,
    action: CreateProxyCluster
  ) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Create,
    });
    return this.createUseCase.execute(action.payload).subscribe({
      next: () => {
        const currentState = ctx.getState();
        ctx.patchState({
          loading: false,
          operationSuccess: true,
          operationId: currentState.operationId + 1,
        });
      },
      error: (error) =>
        ctx.patchState({
          loading: false,
          error,
          operationSuccess: false,
          operationId: ctx.getState().operationId + 1,
        }),
    });
  }

  @Action(UpdateProxyCluster)
  updateCluster(
    ctx: StateContext<ProxyClusterStateModel>,
    action: UpdateProxyCluster
  ) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Update,
    });
    return this.updateUseCase.execute(action.payload).subscribe({
      next: (cluster) =>
        ctx.patchState({
          selected: cluster,
          loading: false,
          operationSuccess: true,
          operationId: ctx.getState().operationId + 1,
        }),
      error: (error) =>
        ctx.patchState({
          loading: false,
          error,
          operationSuccess: false,
          operationId: ctx.getState().operationId + 1,
        }),
    });
  }

  @Action(DeleteProxyCluster)
  deleteCluster(
    ctx: StateContext<ProxyClusterStateModel>,
    action: DeleteProxyCluster
  ) {
    ctx.patchState({
      loading: true,
      error: null,
      operationSuccess: null,
      operationType: OperationType.Delete,
    });
    return this.deleteUseCase.execute(action.payload).subscribe({
      next: (success) =>
        ctx.patchState({
          loading: false,
          operationSuccess: success,
          operationId: ctx.getState().operationId + 1,
        }),
      error: (error) =>
        ctx.patchState({
          loading: false,
          error,
          operationSuccess: false,
          operationId: ctx.getState().operationId + 1,
        }),
    });
  }
}
