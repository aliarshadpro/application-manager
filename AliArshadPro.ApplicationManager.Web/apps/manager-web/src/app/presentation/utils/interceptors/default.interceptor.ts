import { HttpInterceptorFn } from '@angular/common/http';

export const defaultInterceptor: HttpInterceptorFn = (req, next) => {
  // Create headers object
  const headers: Record<string, string> = {
    accept: 'application/json',
  };

  // Only add content-type if it's not already defined
  if (!req.headers.has('content-type')) {
    headers['content-type'] = 'application/json';
  }

  const request = req.clone({
    setHeaders: headers,
  });

  return next(request);
};
