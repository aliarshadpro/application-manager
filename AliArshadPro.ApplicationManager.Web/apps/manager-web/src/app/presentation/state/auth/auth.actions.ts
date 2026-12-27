export class Login {
  static readonly type = '[Auth] LoginComponent';

  constructor(public payload: { username: string; password: string }) {}
}

export class LoginFailure {
  static readonly type = '[Auth] LoginComponent Failure';

  constructor(public payload: { error: string }) {}
}
