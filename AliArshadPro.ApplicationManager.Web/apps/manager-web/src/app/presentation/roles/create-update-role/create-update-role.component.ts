import { Component, effect, inject, OnDestroy, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import { CreateRole, GetRole, RoleState, SetSelectedRole, UpdateRole } from '../../state/role';
import { Button } from 'primeng/button';
import { FormBuilder, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { InputText } from 'primeng/inputtext';
import { Message } from 'primeng/message';
import { Ripple } from 'primeng/ripple';
import { DynamicDialogRef } from 'primeng/dynamicdialog';
import { MessageService } from 'primeng/api';
import { PermissionCheckboxSelectorComponent } from '../../components';
import { registerOperationSuccessToastEffect } from '../../utils/operation-success.effect';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-create-update-role',
  imports: [
    CommonModule,
    Button,
    ReactiveFormsModule,
    InputText,
    Message,
    Ripple,
    PermissionCheckboxSelectorComponent,
  ],
  templateUrl: './create-update-role.component.html',
  styles: ``,
})
export class CreateUpdateRoleComponent implements OnInit, OnDestroy {
  fb: FormBuilder = inject(FormBuilder);
  createUpdateRoleForm: FormGroup | null = null;
  selector = createSelectMap({
    selectedRole: RoleState.selectedRole,
    operationSuccess: RoleState.operationSuccess,
    operationId: RoleState.operationId,
    loading: RoleState.loading,
    error: RoleState.error,
  });
  actions = createDispatchMap({
    createRole: CreateRole,
    updateRole: UpdateRole,
    getRole: GetRole,
    setSelectedRole: SetSelectedRole,
  });
  private readonly ref: DynamicDialogRef = inject(DynamicDialogRef);
  private readonly messageService: MessageService = inject(MessageService);

  constructor() {
    registerOperationSuccessToastEffect({
      loading: () => this.selector.loading(),
      operationSuccess: () => this.selector.operationSuccess(),
      operationId: () => this.selector.operationId(),
      messageService: this.messageService,
      toastKey: 'rolesToast',
      successDetail: 'Operation executed successfully',
      getSuccessDetail: () =>
        this.createUpdateRoleForm?.get('id')?.value
          ? 'Role updated successfully'
          : 'Role created successfully',
      onSuccess: () => this.closeRoleDialog(),
      closeDelayMs: 3000,
    });

    effect(() => {
      if (this.selector.selectedRole() && this.createUpdateRoleForm) {
        const role = this.selector.selectedRole();
        this.createUpdateRoleForm.addControl(
          'id',
          this.fb.control(null, [Validators.required])
        );
        this.createUpdateRoleForm?.updateValueAndValidity();
        this.createUpdateRoleForm?.patchValue({
          id: role?.id,
          name: role?.name,
          permissionIds: role?.permissions?.map((p) => p.id) || [],
        });
      }
    });
  }

  get permissionIdsControl(): FormControl<string[]> {
    return this.createUpdateRoleForm?.get('permissionIds') as FormControl<
      string[]
    >;
  }

  ngOnInit() {
    this.createUpdateRoleForm = this.fb.group({
      name: [
        null,
        [
          Validators.required,
          Validators.minLength(3),
          Validators.pattern(String.raw`^[A-Za-z0-9\s]+$`),
        ],
      ],
      permissionIds: [[], [Validators.required, Validators.minLength(1)]], // Array of selected permission IDs
    });
  }

  onCancelCreateUpdateRole() {
    this.closeRoleDialog();
  }

  onSubmitCreateUpdateRole() {
    if (this.createUpdateRoleForm?.valid) {
      const roleData = this.createUpdateRoleForm?.getRawValue();
      if (roleData.id) {
        this.actions.updateRole(roleData);
      } else {
        this.actions.createRole(roleData);
      }
    } else {
      console.error('Form is invalid');
    }
  }

  closeRoleDialog() {
    this.ref.close();
    this.ref.destroy();
  }

  ngOnDestroy() {
    this.actions.setSelectedRole(null);
  }
}
