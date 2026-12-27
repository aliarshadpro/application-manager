import { Component, computed, effect, inject, model, OnInit, ViewChild, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Table, TableModule } from 'primeng/table';
import { Toolbar } from 'primeng/toolbar';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import {
  DeleteUser,
  GetUser,
  GetUsers,
  SetSelectedUser,
  UserState,
} from '../state/user';
import { OperationType } from '../state/operation-type';
import { SetCurrentTenant, TenantState } from '../state/tenant';
import { Router } from '@angular/router';
import { Ripple } from 'primeng/ripple';
import { User } from '../../core/domain/models';
import { IconField } from 'primeng/iconfield';
import { InputIcon } from 'primeng/inputicon';
import { Button } from 'primeng/button';
import { InputText } from 'primeng/inputtext';
import { IsActivePipe, StatusSeverityPipe } from '../utils/pipes';
import { Tag } from 'primeng/tag';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { CreateUpdateUserComponent } from './create-update-user/create-update-user.component';
import { DialogService } from 'primeng/dynamicdialog';
import { Toast } from 'primeng/toast';
import { HasPermissionDirective } from '../utils/permissions/has-permission.directive';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-users',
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
  templateUrl: './users.component.html',
  styles: ``,
})
export class UsersComponent implements OnInit {
  @ViewChild('usersDt') usersDt!: Table;

  private readonly dialogService: DialogService = inject(DialogService);
  private readonly confirmationService: ConfirmationService =
    inject(ConfirmationService);
  private readonly messageService: MessageService = inject(MessageService);
  private readonly router = inject(Router);

  selectors = createSelectMap({
    users: UserState.users,
    selectedUser: UserState.selectedUser,
    loading: UserState.loading,
    operationSuccess: UserState.operationSuccess,
    operationType: UserState.operationType,
    operationId: UserState.operationId,
    currentTenant: TenantState.currentTenant,
  });

  private readonly actions = createDispatchMap({
    getUsers: GetUsers,
    getUser: GetUser,
    selectedUser: SetSelectedUser,
    deleteUser: DeleteUser,
    setCurrentTenant: SetCurrentTenant,
  });

  users = computed(() => this.selectors.users()?.data ?? []);
  totalRecords = computed(() => this.selectors.users()?.totalRecords ?? 0);

  currentPageNumber = model<number>(0);
  currentPageSize = model<number>(10);

  // Check if component is being used in tenant context
  private isInTenantContext = computed(() => {
    return (
      this.router.url.includes('/tenants/') && this.router.url.includes('/')
    );
  });

  globalFilterFields = ['firstName', 'lastName', 'email', 'userName'];

  columns = [
    {
      name: 'displayName',
      field: 'displayName',
      header: 'Display Name',
      isSortable: true,
    },
    {
      name: 'email',
      field: 'email',
      header: 'Email',
      isSortable: true,
    },
    {
      name: 'userName',
      field: 'userName',
      header: 'Username',
      isSortable: true,
    },
    { name: 'roles', field: '', header: 'Roles' },
    { name: 'isActive', field: 'isActive', header: 'Status', isSortable: true },
  ];

  private lastTenantId: string | null = null;

  constructor() {
    let lastHandledId: number | null = null;
    // Effect to react to tenant changes only
    effect(() => {
      const currentTenant = this.selectors.currentTenant();
      const inTenantContext = this.isInTenantContext();
      const currentTenantId = currentTenant?.id || null;

      // Only refetch if tenant actually changed and we're in tenant context
      if (inTenantContext && this.lastTenantId !== currentTenantId) {
        this.lastTenantId = currentTenantId;
        this.getUsers();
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
              key: 'usersToast',
              severity: 'success',
              summary: 'Success',
              detail: 'User deleted successfully',
              life: 3000,
            });
            this.getUsers();
          } else {
            this.messageService.add({
              key: 'usersToast',
              severity: 'error',
              summary: 'Error',
              detail: 'Failed to delete user',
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
          this.getUsers();
        }

        lastHandledId = operationId;
      }
    });
  }

  ngOnInit(): void {
    // Only clear tenant context if we're NOT in tenant context
    if (!this.isInTenantContext()) {
      this.actions.setCurrentTenant(null);
    }
    this.getUsers();
  }

  getUsers() {
    // Dispatch the action to get users
    this.actions.getUsers({
      pageNumber: this.currentPageNumber() + 1,
      pageSize: this.currentPageSize(),
    });
  }

  onGlobalFilter(table: Table, event: Event) {
    table.filterGlobal((event.target as HTMLInputElement).value, 'contains');
  }

  openNewUserDialog(): void {
    const ref = this.showCreateUpdateUserDialog('New User');
    ref?.onClose.subscribe(() => {
      this.getUsers();
    });
  }

  editUser(rowData: User) {
    // First set the basic user data, then fetch full details
    this.actions.selectedUser(rowData);
    // Fetch full user details including roles and permissions
    this.actions.getUser(rowData.id);
    const ref = this.showCreateUpdateUserDialog('Edit User');
    ref?.onClose.subscribe(() => {
      this.getUsers();
    });
  }

  private showCreateUpdateUserDialog(headerTitle: string) {
    return this.dialogService.open(CreateUpdateUserComponent, {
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

  deleteUser(rowData: User) {
    this.confirmationService.confirm({
      message: `Are you sure you want to delete the user "${rowData.displayName}"? This action cannot be undone.`,
      header: 'Confirm Deletion',
      icon: 'pi pi-exclamation-triangle',
      acceptButtonStyleClass: 'p-button-danger',
      rejectButtonStyleClass: 'p-button-secondary',
      accept: () => {
        this.actions.deleteUser(rowData.id);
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
