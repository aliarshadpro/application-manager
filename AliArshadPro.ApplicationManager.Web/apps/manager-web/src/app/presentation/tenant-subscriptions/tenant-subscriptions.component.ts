import { Component, computed, effect, inject, model, OnInit, ViewChild, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Table, TableModule } from 'primeng/table';
import { Toolbar } from 'primeng/toolbar';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import {
  DeleteTenantSubscription,
  GetTenantSubscription,
  GetTenantSubscriptions,
  SetSelectedTenantSubscription,
  TenantSubscriptionState,
} from '../state/tenant-subscription';
import { OperationType } from '../state/operation-type';
import { Ripple } from 'primeng/ripple';
import { IconField } from 'primeng/iconfield';
import { InputIcon } from 'primeng/inputicon';
import { Button } from 'primeng/button';
import { InputText } from 'primeng/inputtext';
import { IsActivePipe, StatusSeverityPipe } from '../utils/pipes';
import { Tag } from 'primeng/tag';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { DialogService } from 'primeng/dynamicdialog';
import { Toast } from 'primeng/toast';
import { HasPermissionDirective } from '../utils/permissions/has-permission.directive';
import { TenantSubscription } from '../../core/domain/models';
import { CreateUpdateTenantSubscriptionComponent } from './create-update-tenant-subscription/create-update-tenant-subscription.component';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-tenant-subscriptions',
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
    Toast,
    HasPermissionDirective,
    StatusSeverityPipe,
  ],
  providers: [ConfirmationService, DialogService],
  templateUrl: './tenant-subscriptions.component.html',
  styles: ``,
})
export class TenantSubscriptionsComponent implements OnInit {
  @ViewChild('tenantSubscriptionsDt') tenantSubscriptionsDt!: Table;

  private readonly dialogService: DialogService = inject(DialogService);
  private readonly confirmationService: ConfirmationService =
    inject(ConfirmationService);
  private readonly messageService: MessageService = inject(MessageService);

  selectors = createSelectMap({
    tenantSubscriptions: TenantSubscriptionState.tenantSubscriptions,
    selectedTenantSubscription: TenantSubscriptionState.selectedTenantSubscription,
    loading: TenantSubscriptionState.loading,
    operationSuccess: TenantSubscriptionState.operationSuccess,
    operationType: TenantSubscriptionState.operationType,
    operationId: TenantSubscriptionState.operationId,
  });

  private readonly actions = createDispatchMap({
    getTenantSubscriptions: GetTenantSubscriptions,
    getTenantSubscription: GetTenantSubscription,
    selectedTenantSubscription: SetSelectedTenantSubscription,
    deleteTenantSubscription: DeleteTenantSubscription,
  });

  tenantSubscriptions = computed(
    () => this.selectors.tenantSubscriptions()?.data ?? []
  );
  totalRecords = computed(
    () => this.selectors.tenantSubscriptions()?.totalRecords ?? 0
  );

  currentPageNumber = model<number>(0);
  currentPageSize = model<number>(10);

  globalFilterFields = ['subscriptionPlan.title'];

  columns = [
    { name: 'plan', field: 'subscriptionPlan', header: 'Plan', isSortable: false },
    { name: 'seats', field: 'assignedSeats', header: 'Seats', isSortable: false },
    { name: 'startsAt', field: 'startsAt', header: 'Starts', isSortable: true },
    { name: 'expiresAt', field: 'expiresAt', header: 'Expires', isSortable: true },
    { name: 'isActive', field: 'isActive', header: 'Status', isSortable: true },
  ];

  constructor() {
    let lastHandledId: number | null = null;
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
              key: 'tenantSubscriptionsToast',
              severity: 'success',
              summary: 'Success',
              detail: 'Tenant subscription deleted successfully',
              life: 3000,
            });
            this.getTenantSubscriptions();
          } else {
            this.messageService.add({
              key: 'tenantSubscriptionsToast',
              severity: 'error',
              summary: 'Error',
              detail: 'Failed to delete tenant subscription',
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
          this.getTenantSubscriptions();
        }

        lastHandledId = operationId;
      }
    });
  }

  ngOnInit(): void {
    this.getTenantSubscriptions();
  }

  getTenantSubscriptions() {
    this.actions.getTenantSubscriptions({
      pageNumber: this.currentPageNumber() + 1,
      pageSize: this.currentPageSize(),
    });
  }

  onGlobalFilter(table: Table, event: Event) {
    table.filterGlobal((event.target as HTMLInputElement).value, 'contains');
  }

  openNewTenantSubscriptionDialog(): void {
    const ref = this.showCreateUpdateTenantSubscriptionDialog(
      'New Tenant Subscription'
    );
    ref?.onClose.subscribe(() => {
      this.getTenantSubscriptions();
    });
  }

  editTenantSubscription(rowData: TenantSubscription) {
    this.actions.getTenantSubscription(rowData.id);
    const ref = this.showCreateUpdateTenantSubscriptionDialog(
      'Edit Tenant Subscription'
    );
    ref?.onClose.subscribe(() => {
      this.getTenantSubscriptions();
    });
  }

  private showCreateUpdateTenantSubscriptionDialog(headerTitle: string) {
    return this.dialogService.open(CreateUpdateTenantSubscriptionComponent, {
      header: headerTitle,
      modal: true,
      breakpoints: {
        '1199px': '75vw',
        '575px': '90vw',
      },
      width: '50vw',
      draggable: false,
      closeOnEscape: true,
      closable: true,
    });
  }

  deleteTenantSubscription(rowData: TenantSubscription) {
    const planName = rowData.subscriptionPlan?.title ?? 'this subscription';
    this.confirmationService.confirm({
      message: `Are you sure you want to delete "${planName}"? This action cannot be undone.`,
      header: 'Confirm Deletion',
      icon: 'pi pi-exclamation-triangle',
      acceptButtonStyleClass: 'p-button-danger',
      rejectButtonStyleClass: 'p-button-secondary',
      accept: () => {
        this.actions.deleteTenantSubscription(rowData.id);
      },
    });
  }

  pageChange(event: { first: number; rows: number }) {
    this.currentPageNumber.set(event.first);
    this.currentPageSize.set(event.rows);
    this.getTenantSubscriptions();
  }
}
