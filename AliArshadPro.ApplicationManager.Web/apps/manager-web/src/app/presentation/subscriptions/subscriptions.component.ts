import { Component, computed, effect, inject, model, OnInit, ViewChild, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Table, TableModule } from 'primeng/table';
import { Toolbar } from 'primeng/toolbar';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import {
  DeleteSubscription,
  GetSubscription,
  GetSubscriptions,
  SetSelectedSubscription,
  SubscriptionState,
} from '../state/subscription';
import { OperationType } from '../state/operation-type';
import { Ripple } from 'primeng/ripple';
import { SubscriptionPlan } from '../../core/domain/models';
import { IconField } from 'primeng/iconfield';
import { InputIcon } from 'primeng/inputicon';
import { Button } from 'primeng/button';
import { InputText } from 'primeng/inputtext';
import { IsActivePipe, StatusSeverityPipe } from '../utils/pipes';
import { Tag } from 'primeng/tag';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { CreateUpdateSubscriptionComponent } from './create-update-subscription/create-update-subscription.component';
import { DialogService } from 'primeng/dynamicdialog';
import { Toast } from 'primeng/toast';
import { HasPermissionDirective } from '../utils/permissions/has-permission.directive';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-subscriptions',
  imports: [
    CommonModule,
    Ripple,
    IconField,
    InputIcon,
    Button,
    Toolbar,
    TableModule,
    InputText,
    IsActivePipe,
    Tag,
    ConfirmDialog,
    Ripple,
    Toast,
    HasPermissionDirective,
    StatusSeverityPipe,
  ],
  providers: [ConfirmationService, DialogService],
  templateUrl: './subscriptions.component.html',
  styles: ``,
})
export class SubscriptionsComponent implements OnInit {
  @ViewChild('subscriptionsDt') subscriptionsDt!: Table;

  private readonly dialogService: DialogService = inject(DialogService);
  private readonly confirmationService: ConfirmationService =
    inject(ConfirmationService);
  private readonly messageService: MessageService = inject(MessageService);

  selectors = createSelectMap({
    subscriptions: SubscriptionState.subscriptions,
    selectedSubscription: SubscriptionState.selectedSubscription,
    loading: SubscriptionState.loading,
    operationSuccess: SubscriptionState.operationSuccess,
    operationType: SubscriptionState.operationType,
    operationId: SubscriptionState.operationId,
  });

  private readonly actions = createDispatchMap({
    getSubscriptions: GetSubscriptions,
    getSubscription: GetSubscription,
    selectedSubscription: SetSelectedSubscription,
    deleteSubscription: DeleteSubscription,
  });

  subscriptions = computed(() => this.selectors.subscriptions()?.data ?? []);
  totalRecords = computed(
    () => this.selectors.subscriptions()?.totalRecords ?? 0
  );

  currentPageNumber = model<number>(0);
  currentPageSize = model<number>(10);

  globalFilterFields = ['title'];

  columns = [
    {
      name: 'title',
      field: 'title',
      header: 'Plan Name',
      isSortable: true,
    },
    {
      name: 'services',
      field: 'services',
      header: 'Services',
      isSortable: false,
    },
    {
      name: 'assignedToUsers',
      field: 'assignedToUsers',
      header: 'Assigned Users',
      isSortable: false,
    },
    { name: 'isActive', field: 'isActive', header: 'Status', isSortable: true },
  ];

  constructor() {
    let lastHandledId: number | null = null;
    // Effect to handle delete operation result
    effect(() => {
      const operationSuccess = this.selectors.operationSuccess();
      const operationType = this.selectors.operationType();
      const operationId = this.selectors.operationId();
      const loading = this.selectors.loading();

      if (lastHandledId === null) {
        lastHandledId = operationId;
        return;
      }

      if (operationId === lastHandledId) {
        return;
      }

      if (!loading) {
        if (operationType === OperationType.Delete) {
          if (operationSuccess) {
            this.messageService.add({
              key: 'subscriptionsToast',
              severity: 'success',
              summary: 'Success',
              detail: 'Subscription plan deleted successfully',
              life: 3000,
            });
            this.getSubscriptions();
          } else {
            this.messageService.add({
              key: 'subscriptionsToast',
              severity: 'error',
              summary: 'Error',
              detail: 'Failed to delete subscription plan',
              life: 3000,
            });
          }
        }

        if (
          operationSuccess &&
          (operationType === OperationType.Create ||
            operationType === OperationType.Update)
        ) {
          this.currentPageNumber.set(0);
          this.getSubscriptions();
        }

        lastHandledId = operationId;
      }
    });
  }

  ngOnInit(): void {
    this.getSubscriptions();
  }

  getSubscriptions() {
    this.actions.getSubscriptions({
      pageNumber: this.currentPageNumber() + 1,
      pageSize: this.currentPageSize(),
    });
  }

  onGlobalFilter(table: Table, event: Event) {
    table.filterGlobal((event.target as HTMLInputElement).value, 'contains');
  }

  openNewSubscriptionDialog(): void {
    const ref = this.showCreateUpdateSubscriptionDialog(
      'New Subscription Plan'
    );
    ref?.onClose.subscribe(() => {
      this.getSubscriptions();
    });
  }

  editSubscription(rowData: SubscriptionPlan) {
    // Call the details API to get complete subscription data
    this.actions.getSubscription(rowData.id);
    const ref = this.showCreateUpdateSubscriptionDialog(
      'Edit Subscription Plan'
    );
    ref?.onClose.subscribe(() => {
      this.getSubscriptions();
    });
  }

  private showCreateUpdateSubscriptionDialog(headerTitle: string) {
    return this.dialogService.open(CreateUpdateSubscriptionComponent, {
      header: headerTitle,
      modal: true,
      breakpoints: {
        '1199px': '75vw',
        '575px': '90vw',
      },
      width: '60vw',
      draggable: false,
      closeOnEscape: true,
      closable: true,
    });
  }

  deleteSubscription(rowData: SubscriptionPlan) {
    this.confirmationService.confirm({
      message: `Are you sure you want to delete the subscription plan "${rowData.title}"? This action cannot be undone.`,
      header: 'Confirm Deletion',
      icon: 'pi pi-exclamation-triangle',
      acceptButtonStyleClass: 'p-button-danger',
      rejectButtonStyleClass: 'p-button-secondary',
      accept: () => {
        this.actions.deleteSubscription(rowData.id);
      },
    });
  }

  next() {
    this.currentPageNumber.update(
      (current) => current + this.currentPageSize()
    );
  }

  prev() {
    this.currentPageNumber.update(
      (current) => current - this.currentPageSize()
    );
  }

  reset() {
    this.currentPageNumber.set(1);
  }

  pageChange(event: { first: number; rows: number }) {
    this.currentPageNumber.set(event.first);
    this.currentPageSize.set(event.rows);
  }
}
