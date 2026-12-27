import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError } from 'rxjs/operators';
import { throwError } from 'rxjs';
import { createDispatchMap } from '@ngxs/store';
import { Logout } from '../../state/global';
import { inject } from '@angular/core';
import { Router } from '@angular/router';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const { logout } = createDispatchMap({
    logout: Logout,
  });

  const router = inject(Router);
  const activatedRoute = router.routerState.snapshot.root;

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      console.info('Error intercepted:', error);
      if (
        error.status === 401 ||
        error.status === 403 ||
        error.status === 419 ||
        error.status === 440 ||
        error.status === 498 ||
        error.status === 499 ||
        error.status === 0
      ) {
        // Handle unauthorized error, e.g., redirect to login
        console.error('Unauthorized access - redirecting to login');
        logout();
        router
          .navigate(['/', 'auth', 'login'], {
            queryParams: { returnUrl: `/${activatedRoute.url}` },
          })
          .then();
        return throwError(() => error); // Return an empty observable to prevent further propagation
        // You can add logic here to redirect to a login page or show a notification
      } else {
        return throwError(() => error);
      }
    })
  );
};
