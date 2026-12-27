import { AuthorizeToken, CurrentUser } from '../../../core/domain/models';
import { LayoutConfig, LayoutState } from './global.model';

export class LoginSuccess {
  static readonly type = '[Global] LoginComponent Success';

  constructor(public payload: { token: AuthorizeToken }) {}
}

export class Logout {
  static readonly type = '[Global] Logout';
}

// Layout Actions
export class UpdateLayoutConfig {
  static readonly type = '[Layout] Update Config';
  constructor(public payload: Partial<LayoutConfig>) {}
}

export class UpdateLayoutState {
  static readonly type = '[Layout] Update State';
  constructor(public payload: Partial<LayoutState>) {}
}

export class ToggleDarkMode {
  static readonly type = '[Layout] Toggle Dark Mode';
}

export class ToggleMenu {
  static readonly type = '[Layout] Toggle Menu';
}

export class MenuStateChange {
  static readonly type = '[Layout] Menu State Change';
  constructor(public payload: { key: string; routeEvent?: boolean }) {}
}

export class ResetMenu {
  static readonly type = '[Layout] Reset Menu';
}

export class GetUserProfile {
  static readonly type = '[Global] Get User Profile';
}

export class SetUserProfile {
  static readonly type = '[Global] Set User Profile';
  constructor(public payload: CurrentUser | null) {}
}
