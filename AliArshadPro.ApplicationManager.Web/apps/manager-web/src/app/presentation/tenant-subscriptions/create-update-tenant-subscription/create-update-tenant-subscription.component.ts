import { Component, effect, inject, OnDestroy, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import { Button } from 'primeng/button';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { InputText } from 'primeng/inputtext';
import { Message } from 'primeng/message';
import { DynamicDialogRef } from 'primeng/dynamicdialog';
import { MessageService } from 'primeng/api';
import { Select } from 'primeng/select';
import {
  CreateTenantSubscription,
  SetSelectedTenantSubscription,
  TenantSubscriptionState,
  UpdateTenantSubscription,
} from '../../state/tenant-subscription';
import { GetSubscriptionPlansLookup, LookupState } from '../../state/lookup';
import { registerOperationSuccessToastEffect } from '../../utils/operation-success.effect';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-create-update-tenant-subscription',
  imports: [
    CommonModule,
    Button,
    ReactiveFormsModule,
    InputText,
    Message,
    Select,
  ],
  templateUrl: './create-update-tenant-subscription.component.html',
  styles: `
    :host {
      display: block;
      max-height: 85vh;
      overflow-y: auto;
    }
  `,
})
export class CreateUpdateTenantSubscriptionComponent implements OnInit, OnDestroy {
  private readonly ref: DynamicDialogRef = inject(DynamicDialogRef);
  private readonly messageService: MessageService = inject(MessageService);

  fb: FormBuilder = inject(FormBuilder);
  form: FormGroup | null = null;

  selector = createSelectMap({
    selectedTenantSubscription: TenantSubscriptionState.selectedTenantSubscription,
    operationSuccess: TenantSubscriptionState.operationSuccess,
    operationId: TenantSubscriptionState.operationId,
    loading: TenantSubscriptionState.loading,
    error: TenantSubscriptionState.error,
    subscriptionPlans: LookupState.subscriptionPlans,
    lookupLoading: LookupState.loading,
    lookupError: LookupState.error,
  });

  actions = createDispatchMap({
    createTenantSubscription: CreateTenantSubscription,
    updateTenantSubscription: UpdateTenantSubscription,
    setSelectedTenantSubscription: SetSelectedTenantSubscription,
    getSubscriptionPlansLookup: GetSubscriptionPlansLookup,
  });

  constructor() {
    registerOperationSuccessToastEffect({
      loading: () => this.selector.loading(),
      operationSuccess: () => this.selector.operationSuccess(),
      operationId: () => this.selector.operationId(),
      messageService: this.messageService,
      toastKey: 'tenantSubscriptionsToast',
      successDetail: 'Operation executed successfully',
      getSuccessDetail: () =>
        this.form?.get('id')?.value
          ? 'Tenant subscription updated successfully'
          : 'Tenant subscription created successfully',
      onSuccess: () => this.closeDialog(),
      closeDelayMs: 3000,
    });

    effect(() => {
      if (this.selector.selectedTenantSubscription() && this.form) {
        const entity = this.selector.selectedTenantSubscription();
        if (!this.form.get('id')) {
          this.form.addControl('id', this.fb.control(null, [Validators.required]));
        }

        this.form.patchValue({
          id: entity?.id,
          subscriptionPlanId: entity?.subscriptionPlanId,
          startsAt: entity?.startsAt ? entity.startsAt.substring(0, 10) : null,
          expiresAt: entity?.expiresAt ? entity.expiresAt.substring(0, 10) : null,
          maxSeats: entity?.maxSeats,
        });

        this.form.get('subscriptionPlanId')?.disable();
      }
    });
  }

  ngOnInit() {
    this.form = this.fb.group({
      subscriptionPlanId: [null, [Validators.required]],
      startsAt: [null],
      expiresAt: [null],
      maxSeats: [null, [Validators.min(1)]],
    });

    this.actions.getSubscriptionPlansLookup();
  }

  onCancel() {
    this.closeDialog();
  }

  onSubmit() {
    if (!this.form?.valid) {
      this.form?.markAllAsTouched();
      return;
    }

    const raw = this.form.getRawValue();
    const startsAt = raw.startsAt ?? null;
    const expiresAt = raw.expiresAt ?? null;
    const maxSeats = raw.maxSeats !== '' ? raw.maxSeats : null;

    if (raw.id) {
      this.actions.updateTenantSubscription({
        id: raw.id,
        startsAt,
        expiresAt,
        maxSeats,
      });
    } else {
      this.actions.createTenantSubscription({
        subscriptionPlanId: raw.subscriptionPlanId,
        startsAt,
        expiresAt,
        maxSeats,
      });
    }
  }

  closeDialog() {
    this.ref.close();
    this.ref.destroy();
  }

  ngOnDestroy() {
    this.actions.setSelectedTenantSubscription(null);
  }
}
