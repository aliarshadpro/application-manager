import { inject, Injectable } from '@angular/core';
import { Action, Selector, State, StateContext } from '@ngxs/store';
import { ProxyRoute } from '../../../core/domain/models';
import { ListRoutesUseCase } from '../../../core/usecases/proxy';
import { GetProxyRoutes, SetSelectedProxyRoute } from './proxy-route.actions';

export interface ProxyRouteStateModel {
  routes: ProxyRoute[];
  selected: ProxyRoute | null;
  loading: boolean;
  error: string | Error | null;
}

const defaults: ProxyRouteStateModel = {
  routes: [],
  selected: null,
  loading: false,
  error: null,
};

@State<ProxyRouteStateModel>({
  name: 'proxyRoutes',
  defaults,
})
@Injectable()
export class ProxyRouteState {
  private readonly listUseCase: ListRoutesUseCase = inject(ListRoutesUseCase);

  @Selector()
  static routes(state: ProxyRouteStateModel): ProxyRoute[] {
    return state.routes;
  }

  @Selector()
  static selected(state: ProxyRouteStateModel): ProxyRoute | null {
    return state.selected;
  }

  @Selector()
  static loading(state: ProxyRouteStateModel): boolean {
    return state.loading;
  }

  @Action(SetSelectedProxyRoute)
  setSelected(
    ctx: StateContext<ProxyRouteStateModel>,
    action: SetSelectedProxyRoute
  ) {
    ctx.patchState({ selected: action.payload });
  }

  @Action(GetProxyRoutes)
  getRoutes(ctx: StateContext<ProxyRouteStateModel>) {
    ctx.patchState({ loading: true, error: null });
    return this.listUseCase.execute().subscribe({
      next: (routes) => ctx.patchState({ routes, loading: false }),
      error: (error) => ctx.patchState({ loading: false, error }),
    });
  }
}
