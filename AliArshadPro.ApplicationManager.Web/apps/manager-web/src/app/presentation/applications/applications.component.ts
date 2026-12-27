import { Component, computed, effect, inject, model, OnInit, ViewChild, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Table, TableModule } from 'primeng/table';
import { Toolbar } from 'primeng/toolbar';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import {
  ApplicationState,
  DeleteApplication,
  GetApplication,
  GetApplications,
  SetSelectedApplication,
} from '../state/application';
import { OperationType } from '../state/operation-type';
import { Ripple } from 'primeng/ripple';
import { Application } from '../../core/domain/models';
import { IconField } from 'primeng/iconfield';
import { InputIcon } from 'primeng/inputicon';
import { Button } from 'primeng/button';
import { InputText } from 'primeng/inputtext';
import { IsActivePipe, StatusSeverityPipe } from '../utils/pipes';
import { Tag } from 'primeng/tag';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { CreateUpdateApplicationComponent } from './create-update-application/create-update-application.component';
import { DialogService } from 'primeng/dynamicdialog';
import { HasPermissionDirective } from '../utils/permissions/has-permission.directive';
import { Toast } from 'primeng/toast';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-applications',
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
    StatusSeverityPipe,
    Tag,
    ConfirmDialog,
    Ripple,
    Toast,
    HasPermissionDirective,
  ],
  providers: [ConfirmationService, DialogService],
  templateUrl: './applications.component.html',
  styles: ``,
})
export class ApplicationsComponent implements OnInit {
  @ViewChild('applicationsDt') applicationsDt!: Table;
  selectors = createSelectMap({
    applications: ApplicationState.applications,
    selectedApplication: ApplicationState.selectedApplication,
    loading: ApplicationState.loading,
    operationSuccess: ApplicationState.operationSuccess,
    operationType: ApplicationState.operationType,
    operationId: ApplicationState.operationId,
  });
  rows = model(10);
  first = model(0);
  totalRecords = computed(
    () => this.selectors.applications()?.totalRecords ?? 0
  );
  globalFilterValue = model('');
  applications = computed(() => this.selectors.applications()?.data ?? []);
  private readonly dialogService: DialogService = inject(DialogService);
  private readonly confirmationService: ConfirmationService =
    inject(ConfirmationService);
  private readonly messageService: MessageService = inject(MessageService);
  private readonly actions = createDispatchMap({
    getApplications: GetApplications,
    getApplication: GetApplication,
    setSelectedApplication: SetSelectedApplication,
    deleteApplication: DeleteApplication,
  });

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
              key: 'applicationsToast',
              severity: 'success',
              summary: 'Success',
              detail: 'Application deleted successfully',
              life: 3000,
            });
            this.loadApplications();
          } else {
            this.messageService.add({
              key: 'applicationsToast',
              severity: 'error',
              summary: 'Error',
              detail: 'Failed to delete application',
              life: 3000,
            });
          }
        }

        if (
          operationSuccess &&
          (operationType === OperationType.Create ||
            operationType === OperationType.Update)
        ) {
          this.first.set(0);
          this.loadApplications();
        }

        lastHandledId = operationId;
      }
    });
  }

  ngOnInit() {
    this.loadApplications();
  }

  loadApplications() {
    this.actions.getApplications({
      pageNumber: this.first() / this.rows() + 1,
      pageSize: this.rows(),
      search: this.globalFilterValue(),
    });
  }

  onPageChange(event: { first: number; rows: number }) {
    this.first.set(event.first);
    this.rows.set(event.rows);
    this.loadApplications();
  }

  onGlobalFilter(event: Event) {
    const target = event.target as HTMLInputElement;
    this.globalFilterValue.set(target.value);
    this.applicationsDt.filterGlobal(target.value, 'contains');
    this.first.set(0);
    this.loadApplications();
  }

  clear(table: Table) {
    table.clear();
    this.globalFilterValue.set('');
    this.first.set(0);
    this.loadApplications();
  }

  // Severity mapping moved to reusable StatusSeverityPipe

  createApplication() {
    this.actions.setSelectedApplication(null);
    this.dialogService.open(CreateUpdateApplicationComponent, {
      header: 'Create Application',
      width: '90vw',
      height: '90vh',
      modal: true,
      maximizable: true,
      resizable: true,
    });
  }

  editApplication(application: Application) {
    // First clear the selected application
    this.actions.setSelectedApplication(null);

    // Call the GetApplication use case to fetch full application details
    this.actions.getApplication(application.id);

    // Open the dialog - the form will be populated when the application is loaded
    this.dialogService.open(CreateUpdateApplicationComponent, {
      header: 'Update Application',
      width: '90vw',
      height: '90vh',
      modal: true,
      maximizable: true,
      resizable: true,
    });
  }

  deleteApplication(rowData: Application) {
    this.confirmationService.confirm({
      message: `Are you sure you want to delete the application "${rowData?.title}"? This action cannot be undone.`,
      header: 'Confirm Deletion',
      icon: 'pi pi-exclamation-triangle',
      acceptButtonStyleClass: 'p-button-danger',
      rejectButtonStyleClass: 'p-button-secondary',
      accept: () => {
        this.actions.deleteApplication(rowData.id);
      },
    });
  }

  onSort(event: unknown) {
    void event;
    // Implementation for sorting if needed
  }

  onFilter(event: unknown) {
    void event;
    // Implementation for additional filtering if needed
  }
}
