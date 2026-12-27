import {
  ApplicationConfig,
  importProvidersFrom,
  isDevMode,
  provideZoneChangeDetection,
} from '@angular/core';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { provideRouter } from '@angular/router';
import { appRoutes } from './app.routes';
import {
  provideClientHydration,
  withEventReplay,
} from '@angular/platform-browser';
import {
  provideHttpClient,
  withFetch,
  withInterceptors,
} from '@angular/common/http';
import { provideStore } from '@ngxs/store';
import { withNgxsLoggerPlugin } from '@ngxs/logger-plugin';
import { withNgxsReduxDevtoolsPlugin } from '@ngxs/devtools-plugin';
import { StorageOption, withNgxsStoragePlugin } from '@ngxs/storage-plugin';
import { withNgxsFormPlugin } from '@ngxs/form-plugin';
import { withNgxsRouterPlugin } from '@ngxs/router-plugin';
import {
  authTokenInterceptor,
  defaultInterceptor,
  errorInterceptor,
  tenantInterceptor,
} from './presentation/utils/interceptors';
import { GlobalState } from './presentation/state/global';
import { TenantState } from './presentation/state/tenant';
import { CoreModule } from './core/core.module';
import { DataModule } from './data/data.module';
import { providePrimeNG } from 'primeng/config';
import { MessageService } from 'primeng/api';

import Aura from '@primeuix/themes/aura';

export const appConfig: ApplicationConfig = {
  providers: [
    provideClientHydration(withEventReplay()),
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(appRoutes),
    provideHttpClient(
      withInterceptors([
        defaultInterceptor,
        authTokenInterceptor,
        tenantInterceptor,
        errorInterceptor,
      ]),
      withFetch(),
    ),
    provideStore(
      [GlobalState, TenantState],
      withNgxsLoggerPlugin({ disabled: !isDevMode() }),
      withNgxsStoragePlugin({
        keys: ['global'],
        namespace: 'manager-web',
        storage: StorageOption.LocalStorage,
      }),
      withNgxsReduxDevtoolsPlugin({
        disabled: !isDevMode(),
      }),
      withNgxsFormPlugin(),
      withNgxsRouterPlugin(),
    ),
    importProvidersFrom([CoreModule, DataModule]),
    provideAnimationsAsync(),
    MessageService,
    providePrimeNG({
      ripple: true,
      theme: {
        preset: Aura,
        options: { darkModeSelector: '.app-dark' },
      },
    }),
  ],
};
