import { Component, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Card } from 'primeng/card';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import { GetUserProfile, GlobalState } from '../state/global';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-user-profile',
  imports: [CommonModule, Card],
  template: `
    <div class="user-profile-container p-4">
      <p-card header="User Profile" class="user-profile-card">
        @if (selectors?.userProfile) {
        <!--<div
            class="profile-content"
          >
            <div class="profile-header flex align-items-center gap-4 mb-4">
              <p-avatar
                [image]="user.profilePicture || undefined"
                [label]="
                !user.profilePicture
                  ? getInitials(user.firstName, user.lastName)
                  : undefined
              "
                size="xlarge"
                shape="circle"
                class="profile-avatar"
              >
              </p-avatar>
              <div class="profile-info">
                <h2 class="m-0">
                  {{ user.displayName || user.firstName + ' ' + user.lastName }}
                </h2>
                <p class="m-0 text-600">{{ user.email }}</p>
                <p class="m-0 text-500">{{ user.userName }}</p>
              </div>
            </div>

            <div class="profile-details grid">
              <div class="col-12 md:col-6">
                <div class="field">
                  <label class="font-semibold">First Name</label>
                  <p>{{ user.firstName }}</p>
                </div>
                <div class="field">
                  <label class="font-semibold">Last Name</label>
                  <p>{{ user.lastName }}</p>
                </div>
                <div class="field">
                  <label class="font-semibold">Email</label>
                  <p>{{ user.email }}</p>
                </div>
                <div class="field">
                  <label class="font-semibold">Phone Number</label>
                  <p>{{ user.phoneNumber || 'Not provided' }}</p>
                </div>
              </div>

              <div class="col-12 md:col-6">
                <div class="field">
                  <label class="font-semibold">Tenant</label>
                  <p>{{ user.tenant }}</p>
                </div>
                <div class="field">
                  <label class="font-semibold">Last Login</label>
                  <p>{{ user.lastLogin | date : 'medium' }}</p>
                </div>
                <div class="field">
                  <label class="font-semibold">Account Status</label>
                  <p-tag
                    [value]="user.isActive ? 'Active' : 'Inactive'"
                    [severity]="user.isActive ? 'success' : 'danger'"
                  >
                  </p-tag>
                </div>
                <div class="field">
                  <label class="font-semibold">Two-Factor Authentication</label>
                  <p-tag
                    [value]="user.twoFactorEnabled ? 'Enabled' : 'Disabled'"
                    [severity]="user.twoFactorEnabled ? 'success' : 'warning'"
                  >
                  </p-tag>
                </div>
              </div>
            </div>

            <div
              class="profile-roles"
              *ngIf="user.roles && user.roles.length > 0"
            >
              <label class="font-semibold">Roles</label>
              <div class="flex flex-wrap gap-2 mt-2">
                <p-tag
                  *ngFor="let role of user.roles"
                  [value]="role.name"
                  severity="info"
                ></p-tag>
              </div>
            </div>

            <div
              class="profile-permissions"
              *ngIf="user.permissions && user.permissions.length > 0"
            >
              <label class="font-semibold">Permissions</label>
              <div class="flex flex-wrap gap-2 mt-2">
                <p-tag
                  *ngFor="let permission of user.permissions"
                  [value]="permission.name"
                  severity="secondary"
                ></p-tag>
              </div>
            </div>
          </div>-->
        } @else {
        <div class="flex justify-content-center p-4">
          @if (selectors?.loading()) {
          <div>
            <i class="pi pi-spin pi-spinner" style="font-size: 2rem"></i>
          </div>
          } @if (selectors?.error()) {
          <div class="text-red-500">Error: {{ selectors?.error() }}</div>
          }
        </div>
        }
      </p-card>
    </div>
  `,
  styles: `
    .user-profile-container {
      max-width: 800px;
      margin: 0 auto;
    }

    .user-profile-card {
      box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
    }

    .profile-header {
      border-bottom: 1px solid var(--surface-border);
      padding-bottom: 1rem;
    }

    .profile-avatar {
      border: 2px solid var(--primary-color);
    }

    .field {
      margin-bottom: 1rem;
    }

    .field label {
      display: block;
      margin-bottom: 0.25rem;
      color: var(--text-color-secondary);
    }

    .field p {
      margin: 0;
      color: var(--text-color);
    }

    .profile-roles, .profile-permissions {
      margin-top: 1.5rem;
      padding-top: 1rem;
      border-top: 1px solid var(--surface-border);
    }
  `,
})
export class UserProfileComponent implements OnInit {
  readonly selectors = createSelectMap({
    userProfile: GlobalState.userProfile,
    loading: GlobalState.loading,
    error: GlobalState.error,
  });

  readonly actions = createDispatchMap({
    getUserProfile: GetUserProfile,
  });

  ngOnInit(): void {
    this.loadUserProfile();
  }

  getInitials(firstName: string, lastName: string): string {
    const firstInitial = firstName?.charAt(0)?.toUpperCase() || '';
    const lastInitial = lastName?.charAt(0)?.toUpperCase() || '';
    return firstInitial + lastInitial;
  }

  private loadUserProfile(): void {
    this.actions.getUserProfile();
  }
}
