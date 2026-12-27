import { Component, effect, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MenuItem } from 'primeng/api';
import { AppMenuitem } from './app.menuitem';
import { PermissionService } from '../../utils/permissions/permission.service';
import { createSelectMap } from '@ngxs/store';
import { GlobalState } from '../../state/global';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-menu',
  standalone: true,
  imports: [CommonModule, AppMenuitem, RouterModule],
  template: `
    <ul class="layout-menu">
      @for (item of model; track item; let i = $index) { @if (!item.separator) {
      <li app-menuitem [item]="item" [index]="i" [root]="true"></li>
      } @else {
      <li class="menu-separator"></li>
      } }
    </ul>
  `,
})
export class AppMenu {
  model: MenuItem[] = [
    {
      label: '',
      items: [
        { label: 'Dashboard', icon: 'pi pi-fw pi-home', routerLink: ['/'] },
        {
          label: 'Tenants',
          icon: 'pi pi-fw pi-building-columns',
          routerLink: ['/tenants'],
        },
        {
          label: 'Subscriptions',
          icon: 'pi pi-fw pi-objects-column',
          routerLink: ['/subscriptions'],
        },
        {
          label: 'Tenant Subscriptions',
          icon: 'pi pi-fw pi-ticket',
          routerLink: ['/tenant-subscriptions'],
        },
        {
          label: 'Applications',
          icon: 'pi pi-fw pi-tablet',
          routerLink: ['/applications'],
        },
      ],
    },
    {
      label: 'Internal Access Management',
      items: [
        { label: 'Users', icon: 'pi pi-fw pi-users', routerLink: ['/users'] },
        { label: 'Roles', icon: 'pi pi-fw pi-tag', routerLink: ['/roles'] },
      ],
    },
    {
      label: 'Proxy',
      items: [
        {
          label: 'Clusters',
          icon: 'pi pi-fw pi-sitemap',
          routerLink: ['/proxy/clusters'],
        },
        {
          label: 'Routes',
          icon: 'pi pi-fw pi-share-alt',
          routerLink: ['/proxy/routes'],
        },
      ],
    },
  ];
  private readonly selector = createSelectMap({
    userProfile: GlobalState.userProfile,
  });
  private readonly perms = inject(PermissionService);

  constructor() {
    effect(() => {
      if (this.selector.userProfile()) {
        // Deep filter items arrays
        const model = this.model;
        this.model = model
          .map((section) => ({
            ...section,
            items: (section.items || []).filter((i) => this.require(i.label)),
          }))
          .filter(
            (section) => (section.items?.length || 0) > 0 || !section.items
          );
      }
    });
  }

  private can(p: string) {
    return this.perms.has(p);
  }

  // Filter items based on permissions
  private require(label?: string) {
    if (!label) return false;
    switch (label) {
      case 'Tenants':
        return this.can('Permissions.ApplicationTenant.List');
      case 'Subscriptions':
        return this.can('Permissions.SubscriptionPlan.List');
      case 'Tenant Subscriptions':
        return this.can('Permissions.TenantSubscription.List');
      case 'Applications':
        return this.can('Permissions.Application.List');
      case 'Users':
        return this.can('Permissions.ApplicationUser.List');
      case 'Roles':
        return this.can('Permissions.ApplicationRole.List');
      case 'Clusters':
        return this.can('Permissions.ProxyCluster.List');
      case 'Routes':
        return this.can('Permissions.ProxyRoute.List');
      default:
        return true;
    }
  }
}
