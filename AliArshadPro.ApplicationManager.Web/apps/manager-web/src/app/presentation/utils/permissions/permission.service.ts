import { Injectable } from '@angular/core';
import { createSelectMap } from '@ngxs/store';
import { GlobalState } from '../../state/global';

@Injectable({ providedIn: 'root' })
export class PermissionService {
  private readonly selectors = createSelectMap({
    userProfile: GlobalState.userProfile,
    token: GlobalState.token,
  });

  has(permission: string): boolean {
    if (!permission) return false;
    return this.getPermissions().has(permission);
  }

  hasAny(permissions: string[]): boolean {
    const set = this.getPermissions();
    return permissions.some((p) => set.has(p));
  }

  hasAll(permissions: string[]): boolean {
    const set = this.getPermissions();
    return permissions.every((p) => set.has(p));
  }

  private getPermissions(): Set<string> {
    const profile = this.selectors.userProfile();
    const permissions = profile?.permissions ?? [];
    if (!Array.isArray(permissions)) return new Set<string>();

    return new Set<string>(
      permissions.filter((p): p is string => typeof p === 'string')
    );
  }
}
