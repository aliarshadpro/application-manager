import {
  AuthorizeToken,
  CurrentUser,
  Tenant,
} from '../../../core/domain/models';

export interface LayoutConfig {
  preset?: string;
  primary?: string;
  surface?: string | undefined | null;
  darkTheme?: boolean;
  menuMode?: string;
}

export interface LayoutState {
  staticMenuDesktopInactive?: boolean;
  overlayMenuActive?: boolean;
  configSidebarVisible?: boolean;
  staticMenuMobileActive?: boolean;
  menuHoverActive?: boolean;
  showFloatingConfigurator: boolean;
}

export interface GlobalStateModel {
  authorizeToken: AuthorizeToken | null;
  isAuthenticated: boolean;
  userProfile: CurrentUser | null;
  layoutConfig: LayoutConfig;
  layoutState: LayoutState;
  tenant: Tenant | null;
  loading: boolean;
  error: string | null;
}

export const defaultLayoutConfig: LayoutConfig = {
  preset: 'Aura',
  primary: 'blue',
  surface: null,
  darkTheme: false,
  menuMode: 'static',
};

export const defaultLayoutState: LayoutState = {
  staticMenuDesktopInactive: false,
  overlayMenuActive: false,
  configSidebarVisible: false,
  staticMenuMobileActive: false,
  menuHoverActive: false,
  showFloatingConfigurator: false,
};

export const defaultGlobalState: GlobalStateModel = {
  authorizeToken: null,
  isAuthenticated: false,
  userProfile: null,
  layoutConfig: defaultLayoutConfig,
  layoutState: defaultLayoutState,
  tenant: null,
  loading: false,
  error: null,
};
