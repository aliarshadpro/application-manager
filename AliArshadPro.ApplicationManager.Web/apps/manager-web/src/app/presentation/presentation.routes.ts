import { Routes } from '@angular/router';
import { AppLayout } from './layout/component/app.layout';
import { Dashboard } from './dashboard/dashboard';
import { Notfound } from './notfound/notfound';
import { authGuard, permissionGuard } from './utils/guards';
import { AuthState } from './state/auth';
import { provideStates } from '@ngxs/store';
import { TenantState } from './state/tenant';
import { RoleState } from './state/role';
import { UserState } from './state/user';
import { SubscriptionsComponent } from './subscriptions/subscriptions.component';
import { SubscriptionState } from './state/subscription';
import { ApplicationState } from './state/application';
import { LookupState } from './state/lookup';
import { ProxyClusterState, ProxyRouteState } from './state/proxy';
import { TenantSubscriptionState } from './state/tenant-subscription';

export default [
  {
    path: '',
    component: AppLayout,
    canActivate: [authGuard, permissionGuard],
    children: [
      { path: 'dashboard', component: Dashboard, title: 'Dashboard' },
      {
        path: 'tenants',
        providers: [provideStates([TenantState])],
        loadComponent: () =>
          import('./tenants/tenants.component').then((m) => m.TenantsComponent),
        data: { requiredPermission: 'Permissions.ApplicationTenant.List' },
      },
      {
        path: 'tenants/:id/:name',
        providers: [provideStates([TenantState, UserState, RoleState])],
        loadComponent: () =>
          import('./tenants/tenant-details/tenant-details.component').then(
            (m) => m.TenantDetailsComponent,
          ),
        data: { requiredPermission: 'Permissions.ApplicationTenant.View' },
      },
      {
        path: 'roles',
        providers: [provideStates([RoleState])],
        loadComponent: () =>
          import('./roles/roles.component').then((m) => m.RolesComponent),
        data: { requiredPermission: 'Permissions.ApplicationRole.List' },
      },
      {
        path: 'users',
        providers: [provideStates([UserState])],
        loadComponent: () =>
          import('./users/users.component').then((m) => m.UsersComponent),
        data: { requiredPermission: 'Permissions.ApplicationUser.List' },
      },
      {
        path: 'subscriptions',
        providers: [provideStates([SubscriptionState])],
        component: SubscriptionsComponent,
        data: { requiredPermission: 'Permissions.SubscriptionPlan.List' },
      },
      {
        path: 'tenant-subscriptions',
        providers: [provideStates([TenantSubscriptionState])],
        loadComponent: () =>
          import('./tenant-subscriptions/tenant-subscriptions.component').then(
            (m) => m.TenantSubscriptionsComponent
          ),
        data: { requiredPermission: 'Permissions.TenantSubscription.List' },
      },
      {
        path: 'applications',
        providers: [provideStates([ApplicationState])],
        loadComponent: () =>
          import('./applications/applications.component').then(
            (m) => m.ApplicationsComponent,
          ),
        data: { requiredPermission: 'Permissions.Application.List' },
      },
      {
        path: 'proxy/clusters',
        providers: [provideStates([ProxyClusterState])],
        loadComponent: () =>
          import('./proxy/clusters.component').then(
            (m) => m.ProxyClustersComponent,
          ),
        data: { requiredPermission: 'Permissions.ProxyCluster.List' },
      },
      {
        path: 'proxy/routes',
        providers: [provideStates([ProxyRouteState])],
        loadComponent: () =>
          import('./proxy/routes.component').then(
            (m) => m.ProxyRoutesComponent,
          ),
        data: { requiredPermission: 'Permissions.ProxyRoute.List' },
      },
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full',
      },
    ],
    providers: [provideStates([LookupState])],
  },
  { path: 'notfound', component: Notfound },
  {
    path: 'auth',
    providers: [provideStates([AuthState])],
    loadChildren: () => import('./auth/auth.routes'),
  },
  { path: '**', redirectTo: '/notfound' },
] as Routes;
