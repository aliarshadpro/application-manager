import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { PermissionService } from '../permissions/permission.service';
import { MessageService } from 'primeng/api';

// Usage: add route data with one of the following keys
// data: { requiredPermission: 'Permissions.X.Y' }
// data: { requiredPermissionsAny: ['A','B'] }
// data: { requiredPermissionsAll: ['A','B'] }
export const permissionGuard: CanActivateFn = (route, state) => {
  void state;
  const perms = inject(PermissionService);
  const router = inject(Router);
  const messages = inject(MessageService);

  const data = route.data || {};
  let allowed = true;

  if (data['requiredPermission']) {
    allowed = perms.has(data['requiredPermission']);
  } else if (Array.isArray(data['requiredPermissionsAll'])) {
    allowed = perms.hasAll(data['requiredPermissionsAll']);
  } else if (Array.isArray(data['requiredPermissionsAny'])) {
    allowed = perms.hasAny(data['requiredPermissionsAny']);
  }

  if (allowed) return true;

  messages.add({
    severity: 'warn',
    summary: 'Access denied',
    detail: 'You do not have permission to access this page.',
    life: 3000,
  });
  router.navigate(['/notfound']).then();
  return false;
};
