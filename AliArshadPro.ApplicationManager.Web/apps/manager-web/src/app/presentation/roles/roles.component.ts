import { Component, computed, effect, inject, model, OnInit, ViewChild, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Table, TableModule } from 'primeng/table';
import { Toolbar } from 'primeng/toolbar';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import {
  DeleteRole,
  GetRole,
  GetRoles,
  RoleState,
  SetSelectedRole,
} from '../state/role';
import { OperationType } from '../state/operation-type';
import { SetCurrentTenant, TenantState } from '../state/tenant';
import { Router } from '@angular/router';
import { Ripple } from 'primeng/ripple';
import { Role } from '../../core/domain/models';
import { IconField } from 'primeng/iconfield';
import { InputIcon } from 'primeng/inputicon';
import { Button } from 'primeng/button';
import { InputText } from 'primeng/inputtext';
import { IsActivePipe, StatusSeverityPipe } from '../utils/pipes';
import { Tag } from 'primeng/tag';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { CreateUpdateRoleComponent } from './create-update-role/create-update-role.component';
import { DialogService } from 'primeng/dynamicdialog';
import { HasPermissionDirective } from '../utils/permissions/has-permission.directive';
import { Toast } from 'primeng/toast';
import { SetShouldIncludeManager } from '../state/lookup';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-roles',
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
  templateUrl: './roles.component.html',
  styles: ``,
})
export class RolesComponent implements OnInit {
  @ViewChild('rolesDt') rolesDt!: Table;
  selectors = createSelectMap({
    roles: RoleState.roles,
    selectedRole: RoleState.selectedRole,
    loading: RoleState.loading,
    operationSuccess: RoleState.operationSuccess,
    operationType: RoleState.operationType,
    operationId: RoleState.operationId,
    currentTenant: TenantState.currentTenant,
  });
  roles = computed(() => this.selectors.roles()?.data ?? []);
  totalRecords = computed(() => this.selectors.roles()?.totalRecords ?? 0);
  currentPageNumber = model<number>(0);
  currentPageSize = model<number>(10);
  globalFilterFields = ['name'];
  columns = [
    {
      name: 'name',
      field: 'name',
      header: 'Role Name',
      isSortable: true,
    },
    { name: 'isActive', field: 'isActive', header: 'Status', isSortable: true },
  ];
  private readonly dialogService: DialogService = inject(DialogService);
  private readonly confirmationService: ConfirmationService =
    inject(ConfirmationService);
  private readonly messageService: MessageService = inject(MessageService);
  private readonly router = inject(Router);
  private readonly actions = createDispatchMap({
    getRoles: GetRoles,
    getRole: GetRole,
    selectedRole: SetSelectedRole,
    deleteRole: DeleteRole,
    setCurrentTenant: SetCurrentTenant,
    setShouldIncludeManager: SetShouldIncludeManager,
  });
  // Check if component is being used in tenant context
  private readonly isInTenantContext = computed(() => {
    return (
      this.router.url.includes('/tenants/') && this.router.url.includes('/')
    );
  });
  private lastTenantId: string | null = null;

  constructor() {
    let lastHandledId: number | null = null;
    // Effect to react to tenant changes only
    effect(() => {
      const currentTenant = this.selectors.currentTenant();
      const inTenantContext = this.isInTenantContext();
      const currentTenantId = currentTenant?.id || null;

      console.log(
        'In Tenant Context:',
        inTenantContext,
        'Current Tenant ID:',
        currentTenantId,
        'Last Tenant ID:',
        this.lastTenantId
      );

      // Only refetch if tenant actually changed and we're in tenant context
      if (inTenantContext && this.lastTenantId !== currentTenantId) {
        this.lastTenantId = currentTenantId;
        this.getRoles();
      }
    });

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
              key: 'rolesToast',
              severity: 'success',
              summary: 'Success',
              detail: 'Role deleted successfully',
              life: 3000,
            });
            this.getRoles();
          } else {
            this.messageService.add({
              key: 'rolesToast',
              severity: 'error',
              summary: 'Error',
              detail: 'Failed to delete role',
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
          this.getRoles();
        }

        lastHandledId = operationId;
      }
    });
  }

  ngOnInit(): void {
    // Only clear tenant context if we're NOT in tenant context
    if (!this.isInTenantContext()) {
      this.actions.setCurrentTenant(null);
      this.actions.setShouldIncludeManager(true);
    } else {
      this.actions.setShouldIncludeManager(false);
    }
    this.getRoles();
  }

  getRoles() {
    // Dispatch the action to get roles
    this.actions.getRoles({
      pageNumber: this.currentPageNumber() + 1,
      pageSize: this.currentPageSize(),
    });
  }

  onGlobalFilter(table: Table, event: Event) {
    table.filterGlobal((event.target as HTMLInputElement).value, 'contains');
  }

  openNewRoleDialog(): void {
    const ref = this.showCreateUpdateRoleDialog('New Role');
    ref?.onClose.subscribe(() => {
      this.getRoles();
    });
  }

  editRole(rowData: Role) {
    // Fetch the full role details from the API instead of just setting the rowData
    this.actions.getRole(rowData.id);
    const ref = this.showCreateUpdateRoleDialog('Edit Role');
    ref?.onClose.subscribe(() => {
      this.getRoles();
    });
  }

  deleteRole(rowData: Role) {
    this.confirmationService.confirm({
      message: `Are you sure you want to delete the role "${rowData.name}"? This action cannot be undone.`,
      header: 'Confirm Deletion',
      icon: 'pi pi-exclamation-triangle',
      acceptButtonStyleClass: 'p-button-danger',
      rejectButtonStyleClass: 'p-button-secondary',
      accept: () => {
        this.actions.deleteRole(rowData.id);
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

  private showCreateUpdateRoleDialog(headerTitle: string) {
    return this.dialogService.open(CreateUpdateRoleComponent, {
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
}
