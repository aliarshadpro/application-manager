import { inject, Injectable } from '@angular/core';
import { Action, Selector, State, StateContext } from '@ngxs/store';
import { AuthStateModel, defaultAuthState } from './auth.model';
import { Login, LoginFailure } from './auth.actions';
import { catchError, tap } from 'rxjs/operators';
import { of } from 'rxjs';
import { GetAccessTokenUseCase } from '../../../core/usecases/authorize';
import { LoginSuccess } from '../global';

@State<AuthStateModel>({
  name: 'auth',
  defaults: defaultAuthState,
})
@Injectable()
export class AuthState {
  private readonly getAccessTokenUseCase: GetAccessTokenUseCase = inject(
    GetAccessTokenUseCase
  );

  @Selector()
  static error(state: AuthStateModel): string | null {
    return state.error;
  }

  @Selector()
  static loading(state: AuthStateModel): boolean {
    return state.loading;
  }

  @Action(Login)
  login(ctx: StateContext<AuthStateModel>, action: Login) {
    const { username, password } = action.payload;

    ctx.patchState({
      loading: true,
      error: null,
    });

    return this.getAccessTokenUseCase.execute({ username, password }).pipe(
      tap((response) => {
        ctx.dispatch(
          new LoginSuccess({
            token: response,
          })
        );
      }),
      catchError((error) => {
        console.error('LoginComponent error:', error);
        return of(
          ctx.dispatch(
            new LoginFailure({
              error:
                error.error?.error_description ??
                'Authentication failed. Please check your credentials.',
            })
          )
        );
      })
    );
  }

  @Action(LoginFailure)
  loginFailure(ctx: StateContext<AuthStateModel>, action: LoginFailure) {
    ctx.patchState({
      loading: false,
      error: action.payload.error,
    });
  }
}
