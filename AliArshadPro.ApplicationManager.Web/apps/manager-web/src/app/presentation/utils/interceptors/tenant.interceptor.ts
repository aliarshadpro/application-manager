import { HttpInterceptorFn } from '@angular/common/http';
import { createSelectMap } from '@ngxs/store';
import { GlobalState } from '../../state/global';
import { TenantState } from '../../state/tenant';

export const tenantInterceptor: HttpInterceptorFn = (req, next) => {
  const { userProfile, currentTenant } = createSelectMap({
    userProfile: GlobalState.userProfile,
    currentTenant: TenantState.currentTenant,
  });

  if (!req.headers.has('TenantId')) {
    // Prefer current tenant from state over user profile tenant
    const tenantId = currentTenant()?.id || userProfile()?.tenantId;

    if (tenantId) {
      const headers: Record<string, string> = {
        TenantId: `${tenantId}`,
      };

      const request = req.clone({
        setHeaders: headers,
      });

      return next(request);
    }
  }
  return next(req);
};
