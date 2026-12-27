import { Component, computed, effect, inject, OnInit, ChangeDetectionStrategy } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { CheckboxModule } from 'primeng/checkbox';
import { InputText, InputTextModule } from 'primeng/inputtext';
import { PasswordModule } from 'primeng/password';
import { RippleModule } from 'primeng/ripple';
import { AppFloatingConfigurator } from '../../layout/component/app.floatingconfigurator';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import { GlobalState } from '../../state/global';
import { AuthState, Login } from '../../state/auth';
import { Message } from 'primeng/message';
import { toSignal } from '@angular/core/rxjs-interop';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-login',
  standalone: true,
  imports: [
    ButtonModule,
    CheckboxModule,
    InputTextModule,
    PasswordModule,
    ReactiveFormsModule,
    RippleModule,
    AppFloatingConfigurator,
    Message,
    InputText,
  ],
  templateUrl: './login.component.html',
})
export class LoginComponent implements OnInit {
  loginForm!: FormGroup;

  private readonly router = inject(Router);
  private readonly activatedRoute: ActivatedRoute = inject(ActivatedRoute);
  private readonly fb = inject(FormBuilder);

  private readonly params = toSignal(this.activatedRoute.queryParamMap);

  private readonly returnUrl = computed(
    () => this.params()?.get('returnUrl') ?? '/dashboard',
  );

  selector = createSelectMap({
    token: GlobalState.token,
    isAuthenticated: GlobalState.isAuthenticated,
    loading: AuthState.loading,
    error: AuthState.error,
  });

  action = createDispatchMap({
    login: Login,
  });

  constructor() {
    effect(() => {
      if (this.selector.isAuthenticated()) {
        this.router.navigate([this.returnUrl()]).then();
      }
    });
  }

  ngOnInit() {
    // Initialize form
    this.loginForm = this.fb.group({
      username: ['', [Validators.required]],
      password: ['', Validators.required],
    });
  }

  onSubmit() {
    if (this.loginForm.valid) {
      const { username, password } = this.loginForm.value;
      this.action.login({
        username: username,
        password,
      });
    } else {
      // Mark all fields as touched to trigger validation messages
      this.loginForm.markAllAsTouched();
    }
  }
}
