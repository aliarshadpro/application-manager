import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { MenuItem } from 'primeng/api';
import { Menu } from 'primeng/menu';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import { GetUserProfile, GlobalState, Logout } from '../../state/global';
import { Router } from '@angular/router';
import { Ripple } from 'primeng/ripple';
import { Avatar } from 'primeng/avatar';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-profile',
  standalone: true,
  imports: [Menu, Ripple, Avatar],
  template: `
    <p-menu
      #menu
      [model]="items"
      [popup]="true"
      [styleClass]="'top-[11px] right-[-60px]'"
    >
      <ng-template #start>
        <button
          pRipple
          class="relative overflow-hidden w-full border-0 bg-transparent flex items-center p-2 pl-4 hover:bg-surface-100 dark:hover:bg-surface-800 rounded-none cursor-pointer transition-colors duration-200"
        >
          <p-avatar
            image="https://placehold.co/28"
            class="mr-2"
            shape="circle"
          />
          <span class="inline-flex flex-col">
            <span class="font-bold">{{
              selectors.userProfile()?.displayName
            }}</span>
          </span>
        </button>
      </ng-template>
      <ng-template #submenuheader let-item>
        <span class="text-primary font-bold">{{ item.label }}</span>
      </ng-template>
      <ng-template #item let-item>
        <a pRipple class="flex items-center p-menu-item-link">
          <span [class]="item.icon"></span>
          <span class="ml-2">{{ item.label }}</span>
          @if (item.shortcut) {
            <span
              class="ml-auto border border-surface rounded bg-emphasis text-muted-color text-xs p-1"
            >
              {{ item.shortcut }}
            </span>
          }
        </a>
      </ng-template>
    </p-menu>
    <button
      type="button"
      (click)="menu.toggle($event)"
      class="layout-topbar-action"
    >
      <i class="pi pi-user"></i>
      <span>Profile</span>
    </button>
  `,
})
export class AppProfile implements OnInit {
  readonly router: Router = inject(Router);

  readonly selectors = createSelectMap({
    userProfile: GlobalState.userProfile,
    loading: GlobalState.loading,
    error: GlobalState.error,
  });

  readonly actions = createDispatchMap({
    getUserProfile: GetUserProfile,
    logout: Logout,
  });

  readonly items: MenuItem[] = [
    { separator: true },
    {
      label: 'Logout',
      command: () => {
        this.logout();
      },
    },
  ];

  ngOnInit() {
    this.actions.getUserProfile();
  }

  logout() {
    // Implement logout logic here
    console.log('Logout clicked');
    this.actions.logout();
    this.router
      .navigate(['/', 'auth', 'login'], {
        queryParams: { returnUrl: this.router.url },
      })
      .then();
  }
}
