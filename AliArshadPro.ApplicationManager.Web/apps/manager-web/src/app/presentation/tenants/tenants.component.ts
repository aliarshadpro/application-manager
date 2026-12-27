import { Component, computed, effect, inject, model, OnInit, ViewChild, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Table, TableModule } from 'primeng/table';
import { Toolbar } from 'primeng/toolbar';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import {
  DeleteTenant,
  GetTenants,
  SetCurrentTenant,
  SetSelectedTenant,
  TenantState,
} from '../state/tenant';
import { OperationType } from '../state/operation-type';
import { Ripple } from 'primeng/ripple';
import { Tenant } from '../../core/domain/models';
import { IconField } from 'primeng/iconfield';
import { InputIcon } from 'primeng/inputicon';
import { Button, ButtonLabel } from 'primeng/button';
import { InputText } from 'primeng/inputtext';
import { IsActivePipe, StatusSeverityPipe } from '../utils/pipes';
import { Tag } from 'primeng/tag';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { CreateUpdateTenantComponent } from './create-update-tenant/create-update-tenant.component';
import { DialogService } from 'primeng/dynamicdialog';
import { Toast } from 'primeng/toast';
import { HasPermissionDirective } from '../utils/permissions/has-permission.directive';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-tenants',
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
    ButtonLabel,
    Ripple,
    Toast,
    HasPermissionDirective,
    StatusSeverityPipe,
  ],
  providers: [ConfirmationService, DialogService],
  templateUrl: './tenants.component.html',
  styles: ``,
})
export class TenantsComponent implements OnInit {
  @ViewChild('tenantsDt') tenantsDt!: Table;

  private readonly dialogService: DialogService = inject(DialogService);
  private readonly confirmationService: ConfirmationService =
    inject(ConfirmationService);
  private readonly messageService: MessageService = inject(MessageService);
  private readonly router: Router = inject(Router);

  selectors = createSelectMap({
    tenants: TenantState.tenants,
    selectedTenant: TenantState.selectedTenant,
    loading: TenantState.loading,
    operationSuccess: TenantState.operationSuccess,
    operationType: TenantState.operationType,
    operationId: TenantState.operationId,
  });

  private readonly actions = createDispatchMap({
    getTenants: GetTenants,
    selectedTenant: SetSelectedTenant,
    currentTenant: SetCurrentTenant,
    deleteTenant: DeleteTenant,
  });

  tenants = computed(() => this.selectors.tenants()?.data ?? []);
  totalRecords = computed(() => this.selectors.tenants()?.totalRecords ?? 0);

  currentPageNumber = model<number>(0);
  currentPageSize = model<number>(10);
  globalFilterFields = ['organizationName', 'url'];

  columns = [
    {
      name: 'organizationName',
      field: 'organizationName',
      header: 'Organization Name',
      isSortable: true,
    },
    {
      name: 'url',
      field: 'url',
      header: 'URL',
      isSortable: true,
    },
    { name: 'totalUsers', field: '', header: 'Total Users' },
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
              key: 'tenantsToast',
              severity: 'success',
              summary: 'Success',
              detail: 'Tenant deleted successfully',
              life: 3000,
            });
            this.getTenants();
          } else {
            this.messageService.add({
              key: 'tenantsToast',
              severity: 'error',
              summary: 'Error',
              detail: 'Failed to delete tenant',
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
          this.getTenants();
        }

        lastHandledId = operationId;
      }
    });
  }

  ngOnInit(): void {
    this.getTenants();
  }

  getTenants() {
    // Dispatch the action to get tenants
    this.actions.getTenants({
      pageNumber: this.currentPageNumber() + 1,
      pageSize: this.currentPageSize(),
    });
  }

  onGlobalFilter(table: Table, event: Event) {
    table.filterGlobal((event.target as HTMLInputElement).value, 'contains');
  }

  openNewTenantDialog(): void {
    this.actions.selectedTenant(null);
    const ref = this.showCreateUpdateTenantDialog('New Tenant');
    ref?.onClose.subscribe(() => {
      this.getTenants();
    });
  }

  editTenant(rowData: Tenant) {
    this.actions.selectedTenant(rowData);
    const ref = this.showCreateUpdateTenantDialog('Edit Tenant');
    ref?.onClose.subscribe(() => {
      this.getTenants();
    });
  }

  private showCreateUpdateTenantDialog(headerTitle: string) {
    return this.dialogService.open(CreateUpdateTenantComponent, {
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

  deleteTenant(rowData: Tenant) {
    this.confirmationService.confirm({
      message: `Are you sure you want to delete the tenant "${rowData.organizationName}"? This action cannot be undone.`,
      header: 'Confirm Deletion',
      icon: 'pi pi-exclamation-triangle',
      acceptButtonStyleClass: 'p-button-danger',
      rejectButtonStyleClass: 'p-button-secondary',
      accept: () => {
        this.actions.deleteTenant(rowData.id);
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

  navigateToTenantDetails(tenant: Tenant) {
    // Set the tenant as selected and current tenant, then navigate to details page
    this.actions.selectedTenant(tenant);
    this.actions.currentTenant(tenant);
    this.router.navigate([
      '/tenants',
      tenant.id,
      encodeURIComponent(tenant.organizationName),
    ]);
  }

  // isLastPage(): boolean {
  //   return this.customers
  //     ? this.first + this.rows >= this.customers.length
  //     : true;
  // }
  //
  // isFirstPage(): boolean {
  //   return this.customers ? this.first === 0 : true;
  // }
}
