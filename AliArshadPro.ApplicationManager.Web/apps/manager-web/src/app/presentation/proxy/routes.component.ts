import { Component, computed, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import { GetProxyRoutes, ProxyRouteState } from '../state/proxy';
import { TableModule } from 'primeng/table';
import { Toolbar } from 'primeng/toolbar';
import { Tag } from 'primeng/tag';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-proxy-routes',
  standalone: true,
  imports: [CommonModule, TableModule, Toolbar, Tag],
  templateUrl: './routes.component.html',
})
export class ProxyRoutesComponent implements OnInit {
  selectors = createSelectMap({
    routes: ProxyRouteState.routes,
    loading: ProxyRouteState.loading,
  });

  private readonly actions = createDispatchMap({
    getRoutes: GetProxyRoutes,
  });

  routes = computed(() => this.selectors.routes() ?? []);

  ngOnInit(): void {
    this.actions.getRoutes();
  }

  refresh() {
    this.actions.getRoutes();
  }
}

