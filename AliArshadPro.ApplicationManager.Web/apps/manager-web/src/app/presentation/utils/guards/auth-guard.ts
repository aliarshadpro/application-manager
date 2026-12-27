import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import { GlobalState, Logout } from '../../state/global';

export const authGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);

  const { isAuthenticated } = createSelectMap({
    isAuthenticated: GlobalState.isAuthenticated,
  });

  const { logout } = createDispatchMap({
    logout: Logout,
  });

  if (isAuthenticated()) {
    return true;
  }

  logout();

  router
    .navigate(['/', 'auth', 'login'], { queryParams: { returnUrl: state.url } })
    .then();
  return false;
};
