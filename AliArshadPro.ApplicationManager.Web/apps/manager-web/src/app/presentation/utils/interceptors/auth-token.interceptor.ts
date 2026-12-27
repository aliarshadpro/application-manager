import {
  HttpHandlerFn,
  HttpInterceptorFn,
  HttpRequest,
} from '@angular/common/http';
import { createSelectMap } from '@ngxs/store';
import { GlobalState } from '../../state/global';

export const authTokenInterceptor: HttpInterceptorFn = (
  request: HttpRequest<unknown>,
  next: HttpHandlerFn
) => {
  const selectors = createSelectMap({
    token: GlobalState.token,
  });

  // Skip adding the token for the token endpoint
  if (
    request.url.includes('/connect/token') ||
    request.url.includes('/manager/connect/token')
  ) {
    return next(request);
  }

  // Clone the request and add the authorize header if token exists
  if (selectors.token()) {
    const authReq = request.clone({
      setHeaders: {
        Authorization: `Bearer ${selectors.token()?.token}`,
      },
    });
    return next(authReq);
  }

  // If no token, proceed with the original request
  return next(request);
};
