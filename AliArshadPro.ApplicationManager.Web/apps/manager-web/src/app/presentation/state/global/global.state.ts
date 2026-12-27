import { Action, Selector, State, StateContext } from '@ngxs/store';
import { inject, Injectable } from '@angular/core';
import {
  defaultGlobalState,
  GlobalStateModel,
  LayoutConfig,
  LayoutState,
} from './global.model';
import {
  GetUserProfile,
  LoginSuccess,
  Logout,
  SetUserProfile,
  ToggleDarkMode,
  ToggleMenu,
  UpdateLayoutConfig,
  UpdateLayoutState,
} from './global.actions';
import { AuthorizeToken, CurrentUser } from '../../../core/domain/models';
import { GetUserProfileUseCase } from '../../../core/usecases/users';
import { catchError, of, tap } from 'rxjs';

@State<GlobalStateModel>({
  name: 'global',
  defaults: defaultGlobalState,
})
@Injectable()
export class GlobalState {
  private readonly getUserProfileUseCase = inject(GetUserProfileUseCase);

  // Auth Selectors
  @Selector()
  static token(state: GlobalStateModel): AuthorizeToken | null {
    return state.authorizeToken;
  }

  @Selector()
  static isAuthenticated(state: GlobalStateModel): boolean {
    return state.isAuthenticated;
  }

  @Selector()
  static userProfile(state: GlobalStateModel): CurrentUser | null {
    return state.userProfile;
  }

  @Selector()
  static loading(state: GlobalStateModel): boolean {
    return state.loading;
  }

  @Selector()
  static error(state: GlobalStateModel): string | null {
    return state.error;
  }

  // Layout Selectors
  @Selector()
  static layoutConfig(state: GlobalStateModel): LayoutConfig {
    return state.layoutConfig;
  }

  @Selector()
  static layoutState(state: GlobalStateModel): LayoutState {
    return state.layoutState;
  }

  @Selector()
  static isDarkTheme(state: GlobalStateModel): boolean {
    return state.layoutConfig.darkTheme || false;
  }

  @Selector()
  static theme(state: GlobalStateModel): string {
    return state.layoutConfig.darkTheme ? 'light' : 'dark';
  }

  @Selector()
  static isSidebarActive(state: GlobalStateModel): boolean {
    return (
      (state.layoutState.overlayMenuActive ??
        state.layoutState.staticMenuMobileActive) ||
      false
    );
  }

  @Selector()
  static overlayOpen(state: GlobalStateModel): boolean {
    return state.layoutState.overlayMenuActive ?? false;
  }

  // Auth Actions
  @Action(LoginSuccess)
  loginSuccess(ctx: StateContext<GlobalStateModel>, action: LoginSuccess) {
    const { token } = action.payload;

    ctx.patchState({
      authorizeToken: token,
      userProfile: null,
      isAuthenticated: true,
    });
  }

  @Action(Logout)
  logout(ctx: StateContext<GlobalStateModel>) {
    /// TODO: call logout use case
    ctx.patchState(defaultGlobalState);
  }

  @Action(GetUserProfile)
  getUserProfile(ctx: StateContext<GlobalStateModel>) {
    ctx.patchState({ loading: true, error: null });

    return this.getUserProfileUseCase.execute().pipe(
      tap((userProfile) => {
        ctx.patchState({ userProfile, loading: false });
      }),
      catchError((error) => {
        ctx.patchState({
          error: error.message || 'Failed to load user profile',
          loading: false,
        });
        return of(error);
      })
    );
  }

  @Action(SetUserProfile)
  setUserProfile(ctx: StateContext<GlobalStateModel>, action: SetUserProfile) {
    ctx.patchState({ userProfile: action.payload });
  }

  // Layout Actions
  @Action(UpdateLayoutConfig)
  updateLayoutConfig(
    ctx: StateContext<GlobalStateModel>,
    action: UpdateLayoutConfig
  ) {
    const state = ctx.getState();
    const updatedConfig = { ...state.layoutConfig, ...action.payload };

    ctx.patchState({
      layoutConfig: updatedConfig,
    });

    // Handle dark mode changes
    if (action.payload.darkTheme !== undefined) {
      this.toggleDarkMode(updatedConfig);
    }
  }

  @Action(UpdateLayoutState)
  updateLayoutState(
    ctx: StateContext<GlobalStateModel>,
    action: UpdateLayoutState
  ) {
    const state = ctx.getState();
    ctx.patchState({
      layoutState: { ...state.layoutState, ...action.payload },
    });
  }

  @Action(ToggleDarkMode)
  toggleDarkModeAction(ctx: StateContext<GlobalStateModel>) {
    const state = ctx.getState();
    const updatedConfig = {
      ...state.layoutConfig,
      darkTheme: !state.layoutConfig.darkTheme,
    };

    ctx.patchState({
      layoutConfig: updatedConfig,
    });

    // Apply dark mode
    this.toggleDarkMode(updatedConfig);
  }

  @Action(ToggleMenu)
  toggleMenu(ctx: StateContext<GlobalStateModel>) {
    const state = ctx.getState();
    const isOverlay = state.layoutConfig.menuMode === 'overlay';
    const isDesktop = this.isDesktop();

    if (isOverlay) {
      const overlayMenuActive = !state.layoutState.overlayMenuActive;
      ctx.patchState({
        layoutState: {
          ...state.layoutState,
          overlayMenuActive,
        },
      });
    } else if (isDesktop) {
      ctx.patchState({
        layoutState: {
          ...state.layoutState,
          staticMenuDesktopInactive:
            !state.layoutState.staticMenuDesktopInactive,
        },
      });
    } else {
      const staticMenuMobileActive = !state.layoutState.staticMenuMobileActive;
      ctx.patchState({
        layoutState: {
          ...state.layoutState,
          staticMenuMobileActive,
        },
      });
    }
  }

  // Helper methods
  private toggleDarkMode(config: LayoutConfig): void {
    if (config.darkTheme) {
      document.documentElement.classList.add('app-dark');
    } else {
      document.documentElement.classList.remove('app-dark');
    }
  }

  private isDesktop(): boolean {
    return window.innerWidth > 991;
  }
}
