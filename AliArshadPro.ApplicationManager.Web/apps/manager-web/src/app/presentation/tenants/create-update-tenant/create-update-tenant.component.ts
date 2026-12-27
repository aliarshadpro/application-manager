import { Component, effect, inject, model, OnDestroy, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import {
  CreateTenant,
  SetSelectedTenant,
  TenantState,
  UpdateTenant,
} from '../../state/tenant';
import { Button } from 'primeng/button';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { InputText } from 'primeng/inputtext';
import { Message } from 'primeng/message';
import { Ripple } from 'primeng/ripple';
import { DynamicDialogRef } from 'primeng/dynamicdialog';
import { Subscription } from 'rxjs';
import { MessageService } from 'primeng/api';
import { registerOperationSuccessToastEffect } from '../../utils/operation-success.effect';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-create-update-tenant',
  imports: [
    CommonModule,
    Button,
    ReactiveFormsModule,
    InputText,
    Message,
    Ripple,
    Ripple,
  ],
  templateUrl: './create-update-tenant.component.html',
  styles: ``,
})
export class CreateUpdateTenantComponent implements OnInit, OnDestroy {
  fb: FormBuilder = inject(FormBuilder);
  createUpdateTenantForm = model<FormGroup | null>(null);
  selector = createSelectMap({
    selectedTenant: TenantState.selectedTenant,
    operationSuccess: TenantState.operationSuccess,
    operationId: TenantState.operationId,
    loading: TenantState.loading,
    error: TenantState.error,
  });
  actions = createDispatchMap({
    createTenant: CreateTenant,
    updateTenant: UpdateTenant,
    setSelectedTenant: SetSelectedTenant,
  });
  organizationNameInputSub$: Subscription | undefined = undefined;
  private readonly ref: DynamicDialogRef = inject(DynamicDialogRef);
  private readonly messageService: MessageService = inject(MessageService);

  constructor() {
    registerOperationSuccessToastEffect({
      loading: () => this.selector.loading(),
      operationSuccess: () => this.selector.operationSuccess(),
      operationId: () => this.selector.operationId(),
      messageService: this.messageService,
      toastKey: 'tenantsToast',
      successDetail: 'Operation executed successfully',
      getSuccessDetail: () =>
        this.createUpdateTenantForm()?.get('id')?.value
          ? 'Tenant updated successfully'
          : 'Tenant created successfully',
      onSuccess: () => this.closeTenantDialog(),
      closeDelayMs: 3000,
    });

    effect(() => {
      if (this.selector.selectedTenant()) {
        const tenant = this.selector.selectedTenant();
        this.createUpdateTenantForm.update((value) => {
          value?.addControl('id', this.fb.control(null, [Validators.required]));
          return value;
        });
        this.createUpdateTenantForm()?.updateValueAndValidity();
        this.createUpdateTenantForm()?.patchValue({
          id: tenant?.id,
          organizationName: tenant?.organizationName,
          url: tenant?.url,
        });
      }
    });
  }

  ngOnInit() {
    this.createUpdateTenantForm.set(
      this.fb.group({
        organizationName: [
          null,
          [
            Validators.required,
            Validators.minLength(3),
            Validators.pattern('^[A-Za-z0-9\\s]+$'),
          ],
        ],
        url: [{ value: null, disabled: true }, []],
      })
    );

    this.organizationNameInputSub$ = this.createUpdateTenantForm()
      ?.get('organizationName')
      ?.valueChanges.subscribe((value: string) => {
        const urlSafeSubdomain = this.toUrlSafeSubdomain(value);
        this.createUpdateTenantForm()
          ?.get('url')
          ?.setValue(`https://${urlSafeSubdomain}.example.com`);
      });
  }

  onCancelCreateUpdateTenant() {
    this.closeTenantDialog();
  }

  onSubmitCreateUpdateTenant() {
    if (this.createUpdateTenantForm()?.valid) {
      const tenantData = this.createUpdateTenantForm()?.getRawValue();
      if (tenantData.id) {
        this.actions.updateTenant(tenantData);
      } else {
        this.actions.createTenant(tenantData);
      }
    } else {
      console.error('Form is invalid');
    }
  }

  closeTenantDialog() {
    this.ref.close();
    this.ref.destroy();
  }

  ngOnDestroy() {
    this.organizationNameInputSub$?.unsubscribe();
    this.actions.setSelectedTenant(null);
    this.createUpdateTenantForm()?.reset();
  }

  private toUrlSafeSubdomain(input: string) {
    return input
      .toLowerCase()
      .trim()
      .replace(/\s+/g, '-') // Replace spaces with dashes
      .replace(/[^a-z0-9-]/g, '') // Remove invalid chars
      .replace(/-+/g, '-') // Replace multiple dashes with single dash
      .replace(/^-+|-+$/g, '') // Remove leading/trailing dashes
      .substring(0, 63); // Limit to 63 chars for DNS compliance
  }
}
