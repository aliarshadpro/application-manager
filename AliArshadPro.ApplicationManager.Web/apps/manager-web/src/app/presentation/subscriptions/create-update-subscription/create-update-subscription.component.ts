import { Component, effect, inject, OnDestroy, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import {
  CreateSubscription,
  SetSelectedSubscription,
  SubscriptionState,
  UpdateSubscription,
} from '../../state/subscription';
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
import { MessageService } from 'primeng/api';
import {
  GetApplicationsLookup,
  GetGroupedServicesLookup,
  GetServicesLookup,
  LookupState,
} from '../../state/lookup';
import { registerOperationSuccessToastEffect } from '../../utils/operation-success.effect';
import { ServiceLookup } from '../../../core/domain/models/grouped-services-lookup';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-create-update-subscription',
  imports: [
    CommonModule,
    Button,
    ReactiveFormsModule,
    InputText,
    Message,
    Ripple,
  ],
  templateUrl: './create-update-subscription.component.html',
  styles: ``,
})
export class CreateUpdateSubscriptionComponent implements OnInit, OnDestroy {
  private readonly ref: DynamicDialogRef = inject(DynamicDialogRef);
  private readonly messageService: MessageService = inject(MessageService);

  fb: FormBuilder = inject(FormBuilder);
  createUpdateSubscriptionForm: FormGroup | null = null;

  // Properties for the new selection mechanism
  selectedServiceIds: string[] = [];

  selector = createSelectMap({
    selectedSubscription: SubscriptionState.selectedSubscription,
    operationSuccess: SubscriptionState.operationSuccess,
    operationId: SubscriptionState.operationId,
    loading: SubscriptionState.loading,
    error: SubscriptionState.error,
    // Lookup selectors
    applications: LookupState.applications,
    services: LookupState.services,
    groupedServices: LookupState.groupedServices,
    lookupLoading: LookupState.loading,
    lookupError: LookupState.error,
  });

  actions = createDispatchMap({
    createSubscription: CreateSubscription,
    updateSubscription: UpdateSubscription,
    setSelectedSubscription: SetSelectedSubscription,
    // Lookup actions
    getApplicationsLookup: GetApplicationsLookup,
    getServicesLookup: GetServicesLookup,
    getGroupedServicesLookup: GetGroupedServicesLookup,
  });

  constructor() {
    registerOperationSuccessToastEffect({
      loading: () => this.selector.loading(),
      operationSuccess: () => this.selector.operationSuccess(),
      operationId: () => this.selector.operationId(),
      messageService: this.messageService,
      toastKey: 'subscriptionsToast',
      successDetail: 'Operation executed successfully',
      getSuccessDetail: () =>
        this.createUpdateSubscriptionForm?.get('id')?.value
          ? 'Subscription plan updated successfully'
          : 'Subscription plan created successfully',
      onSuccess: () => this.closeSubscriptionDialog(),
      closeDelayMs: 3000,
    });

    effect(() => {
      if (
        this.selector.selectedSubscription() &&
        this.createUpdateSubscriptionForm
      ) {
        const subscription = this.selector.selectedSubscription();
        this.createUpdateSubscriptionForm.addControl(
          'id',
          this.fb.control(null, [Validators.required])
        );
        this.createUpdateSubscriptionForm?.updateValueAndValidity();

        // Update local selection state
        this.selectedServiceIds = subscription?.services.map((s) => s.id) || [];

        this.createUpdateSubscriptionForm?.patchValue({
          id: subscription?.id,
          title: subscription?.title,
          serviceIds: this.selectedServiceIds,
        });

        // Load grouped services
        this.loadGroupedServices();
      }

      // Handle lookup errors
      if (this.selector.lookupError()) {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to load lookup data',
          key: 'subscriptionsToast',
          life: 3000,
        });
      }

      // Handle services loading for caching
      const services = this.selector.services();
      if (services && services.length > 0) {
        // We need to determine which application these services belong to
        // Since we track what we're loading, we can match them
        // For now, let's just use them as they come from the state
        // This will be resolved when we actually load services for each app
      }
    });
  }

  ngOnInit() {
    this.createUpdateSubscriptionForm = this.fb.group({
      title: [
        null,
        [
          Validators.required,
          Validators.minLength(3),
          Validators.pattern('^[A-Za-z0-9\\s]+$'),
        ],
      ],
      serviceIds: [[], [Validators.required]],
    });

    this.loadApplications();
    this.loadGroupedServices();
  }

  onCancelCreateUpdateSubscription() {
    this.closeSubscriptionDialog();
  }

  onSubmitCreateUpdateSubscription() {
    if (this.createUpdateSubscriptionForm?.valid) {
      const subscriptionData = this.createUpdateSubscriptionForm?.getRawValue();
      if (subscriptionData.id) {
        this.actions.updateSubscription(subscriptionData);
      } else {
        this.actions.createSubscription(subscriptionData);
      }
    } else {
      console.error('Form is invalid');
    }
  }

  closeSubscriptionDialog() {
    this.ref.close();
    this.ref.destroy();
  }

  private loadApplications() {
    this.actions.getApplicationsLookup();
  }

  private loadServices(applicationId: string) {
    this.actions.getServicesLookup({ applicationId });
  }

  private loadGroupedServices() {
    this.actions.getGroupedServicesLookup();
  }

  // Helper methods for grouped services view
  getServicesForApp(applicationId: string): ServiceLookup[] {
    const groupedServices = this.selector.groupedServices();
    const appGroup = groupedServices?.find(
      (group) => group.applicationId === applicationId
    );
    return appGroup?.services || [];
  }

  getSelectedServicesForApp(applicationId: string): string[] {
    const appServices = this.getServicesForApp(applicationId);
    return this.selectedServiceIds.filter((serviceId) =>
      appServices.some((service) => service.id === serviceId)
    );
  }

  getSelectedApplicationsCount(): number {
    const selectedApps = new Set<string>();
    const groupedServices = this.selector.groupedServices() || [];

    for (const serviceId of this.selectedServiceIds) {
      for (const appGroup of groupedServices) {
        if (appGroup.services.some((service) => service.id === serviceId)) {
          selectedApps.add(appGroup.applicationId);
          break;
        }
      }
    }

    return selectedApps.size;
  }

  toggleAllServicesForApp(applicationId: string) {
    const appServices = this.getServicesForApp(applicationId);
    const selectedForApp = this.getSelectedServicesForApp(applicationId);

    if (selectedForApp.length === appServices.length) {
      // Deselect all services for this app
      this.selectedServiceIds = this.selectedServiceIds.filter(
        (serviceId) => !appServices.some((service) => service.id === serviceId)
      );
    } else {
      // Select all services for this app
      const servicesToAdd = appServices
        .filter((service) => !this.selectedServiceIds.includes(service.id))
        .map((service) => service.id);

      this.selectedServiceIds = [...this.selectedServiceIds, ...servicesToAdd];
    }

    // Update form control
    this.createUpdateSubscriptionForm
      ?.get('serviceIds')
      ?.setValue(this.selectedServiceIds);
  }

  clearAllServices() {
    this.selectedServiceIds = [];
    this.createUpdateSubscriptionForm?.get('serviceIds')?.setValue([]);
  }

  onServiceToggle(serviceId: string, event?: Event) {
    // Prevent default for keyboard events
    if (event) {
      event.preventDefault();
    }

    const index = this.selectedServiceIds.indexOf(serviceId);
    if (index > -1) {
      // Remove service
      this.selectedServiceIds = this.selectedServiceIds.filter(
        (id) => id !== serviceId
      );
    } else {
      // Add service
      this.selectedServiceIds = [...this.selectedServiceIds, serviceId];
    }

    // Update form control
    this.createUpdateSubscriptionForm
      ?.get('serviceIds')
      ?.setValue(this.selectedServiceIds);
  }

  ngOnDestroy() {
    this.actions.setSelectedSubscription(null);
  }
}
