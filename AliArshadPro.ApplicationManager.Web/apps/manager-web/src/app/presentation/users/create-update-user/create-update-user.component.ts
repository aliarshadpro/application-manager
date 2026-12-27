import { Component, effect, inject, OnDestroy, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import { CreateUser, SetSelectedUser, UpdateUser, UserState } from '../../state/user';
import {
  GetRolesLookup,
  GetTenantSubscriptionsLookup,
  LookupState,
} from '../../state/lookup';
import { Button } from 'primeng/button';
import { FormBuilder, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { InputText } from 'primeng/inputtext';
import { DynamicDialogRef } from 'primeng/dynamicdialog';
import { MessageService } from 'primeng/api';
import { CheckboxModule } from 'primeng/checkbox';
import { PermissionCheckboxSelectorComponent, RoleCheckboxSelectorComponent } from '../../components';
import { Password } from 'primeng/password';
import { Message } from 'primeng/message';
import { Step, StepList, StepPanel, StepPanels, Stepper } from 'primeng/stepper';
import { Select } from 'primeng/select';
import { registerOperationSuccessToastEffect } from '../../utils/operation-success.effect';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-create-update-user',
  imports: [
    CommonModule,
    Button,
    ReactiveFormsModule,
    InputText,
    CheckboxModule,
    PermissionCheckboxSelectorComponent,
    RoleCheckboxSelectorComponent,
    Password,
    Message,
    Stepper,
    StepList,
    Step,
    StepPanel,
    StepPanels,
    Select,
  ],
  templateUrl: './create-update-user.component.html',
  styles: ``,
})
export class CreateUpdateUserComponent implements OnInit, OnDestroy {
  fb: FormBuilder = inject(FormBuilder);
  createUpdateUserForm: FormGroup | null = null;
  selector = createSelectMap({
    selectedUser: UserState.selectedUser,
    operationSuccess: UserState.operationSuccess,
    operationId: UserState.operationId,
    loading: UserState.loading,
    error: UserState.error,
    roles: LookupState.roles,
    tenantSubscriptions: LookupState.tenantSubscriptions,
  });
  actions = createDispatchMap({
    createUser: CreateUser,
    updateUser: UpdateUser,
    setSelectedUser: SetSelectedUser,
    getRolesLookup: GetRolesLookup,
    getTenantSubscriptionsLookup: GetTenantSubscriptionsLookup,
  });
  private readonly ref: DynamicDialogRef = inject(DynamicDialogRef);
  private readonly messageService: MessageService = inject(MessageService);

  constructor() {
    registerOperationSuccessToastEffect({
      loading: () => this.selector.loading(),
      operationSuccess: () => this.selector.operationSuccess(),
      operationId: () => this.selector.operationId(),
      messageService: this.messageService,
      toastKey: 'usersToast',
      successDetail: 'User operation executed successfully',
      getSuccessDetail: () =>
        this.createUpdateUserForm?.get('id')?.value
          ? 'User updated successfully'
          : 'User created successfully',
      onSuccess: () => this.closeUserDialog(),
      closeDelayMs: 3000,
    });

    effect(() => {
      if (this.selector.selectedUser() && this.createUpdateUserForm) {
        this.patchFormWithUserData();
        this.createUpdateUserForm.removeControl('password');
        this.createUpdateUserForm.updateValueAndValidity();
      }
    });
  }

  get permissionIdsControl(): FormControl<string[]> {
    return this.createUpdateUserForm?.get('permissionIds') as FormControl<
      string[]
    >;
  }

  get rolesIdControl(): FormControl<string[]> {
    return this.createUpdateUserForm?.get('rolesId') as FormControl<string[]>;
  }

  ngOnInit() {
    this.createUpdateUserForm = this.fb.group({
      firstName: [
        null,
        [Validators.minLength(2), Validators.pattern('^[A-Za-z\\s]+$')],
      ],
      lastName: [
        null,
        [Validators.minLength(2), Validators.pattern('^[A-Za-z\\s]+$')],
      ],
      displayName: [
        null,
        [
          Validators.required,
          Validators.minLength(2),
          Validators.pattern('^[A-Za-z\\s]+$'),
        ],
      ],
      email: [null, [Validators.required, Validators.email]],
      userName: [
        null,
        [
          Validators.required,
          Validators.minLength(3),
          Validators.pattern('^[A-Za-z0-9_-]+$'),
        ],
      ],
      password: [null, [Validators.required, Validators.minLength(6)]],
      phoneNumber: [null],
      rolesId: [null, [Validators.required, Validators.minLength(1)]],
      permissionIds: [null, []],
      tenantSubscriptionId: [null],
      emailConfirmed: [{ value: true, disabled: true }],
      phoneNumberConfirmed: [{ value: false, disabled: true }],
      twoFactorEnabled: [{ value: false, disabled: true }],
      lockoutEnabled: [{ value: false, disabled: true }],
    });

    // Load roles lookup for the role name conversion
    this.actions.getRolesLookup();
    this.actions.getTenantSubscriptionsLookup();

    // Patch form with selected user data if available
    if (this.selector.selectedUser()) {
      this.patchFormWithUserData();
    }
  }

  onCancelCreateUpdateUser() {
    this.closeUserDialog();
  }

  onSubmitCreateUpdateUser() {
    if (this.createUpdateUserForm?.valid) {
      const formData = this.createUpdateUserForm?.getRawValue();

      const userData = {
        ...formData,
        tenantId: 'current-tenant-id',
      };

      if (userData.id) {
        this.actions.updateUser(userData);
      } else {
        this.actions.createUser(userData);
      }
    } else {
      console.error('Form is invalid');
      this.markFormGroupTouched();
    }
  }

  closeUserDialog() {
    this.ref.close();
    this.ref.destroy();
  }

  ngOnDestroy() {
    this.actions.setSelectedUser(null);
  }

  private markFormGroupTouched() {
    Object.keys(this.createUpdateUserForm?.controls || {}).forEach((key) => {
      const control = this.createUpdateUserForm?.get(key);
      control?.markAsTouched();
    });
  }

  private patchFormWithUserData() {
    const user = this.selector.selectedUser();
    if (!user || !this.createUpdateUserForm) return;

    // Add id control for update operations
    if (!this.createUpdateUserForm.get('id')) {
      this.createUpdateUserForm.addControl(
        'id',
        this.fb.control(user.id, [Validators.required]),
      );
    }

    this.createUpdateUserForm.updateValueAndValidity();
    this.createUpdateUserForm.patchValue({
      id: user.id,
      firstName: user.firstName,
      lastName: user.lastName,
      displayName: user.displayName,
      email: user.email,
      userName: user.userName,
      phoneNumber: user.phoneNumber,
      rolesId: user.roles?.map((r) => r.id) || [],
      permissionIds: user.permissions?.map((p) => p.id) || [],
      tenantSubscriptionId: user.tenantSubscriptionId ?? null,
      emailConfirmed: user.emailConfirmed,
      phoneNumberConfirmed: user.phoneNumberConfirmed,
      twoFactorEnabled: user.twoFactorEnabled,
      lockoutEnabled: user.lockoutEnabled,
    });
  }
}
