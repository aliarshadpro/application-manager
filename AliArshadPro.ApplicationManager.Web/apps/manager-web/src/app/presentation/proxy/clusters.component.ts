import { Component, computed, effect, inject, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import {
  DeleteProxyCluster,
  GetProxyCluster,
  GetProxyClusters,
  ProxyClusterState,
  SetSelectedProxyCluster
} from '../state/proxy';
import { OperationType } from '../state/operation-type';
import { TableModule } from 'primeng/table';
import { Toolbar } from 'primeng/toolbar';
import { Tag } from 'primeng/tag';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { DialogService } from 'primeng/dynamicdialog';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Toast } from 'primeng/toast';
import { ProxyCluster } from '../../core/domain/models';
import { CreateUpdateClusterComponent } from './create-update-cluster/create-update-cluster.component';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-proxy-clusters',
  standalone: true,
  imports: [CommonModule, TableModule, Toolbar, Tag, ConfirmDialog, Toast],
  providers: [ConfirmationService, DialogService],
  templateUrl: './clusters.component.html',
})
export class ProxyClustersComponent implements OnInit {
  private readonly dialogService: DialogService = inject(DialogService);
  private readonly messageService: MessageService = inject(MessageService);
  private readonly confirmationService: ConfirmationService =
    inject(ConfirmationService);

  selectors = createSelectMap({
    clusters: ProxyClusterState.clusters,
    loading: ProxyClusterState.loading,
    operationSuccess: ProxyClusterState.operationSuccess,
    operationType: ProxyClusterState.operationType,
    operationId: ProxyClusterState.operationId,
  });

  private readonly actions = createDispatchMap({
    getClusters: GetProxyClusters,
    getCluster: GetProxyCluster,
    setSelected: SetSelectedProxyCluster,
    deleteCluster: DeleteProxyCluster,
  });

  clusters = computed(() => this.selectors.clusters() ?? []);

  constructor() {
    let lastHandledId: number | null = null;
    // show toast on successful operations
    effect(() => {
      const success = this.selectors.operationSuccess();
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
          if (success) {
            this.messageService.add({
              key: 'proxyToast',
              severity: 'success',
              summary: 'Success',
              detail: 'Cluster deleted successfully',
              life: 2000,
            });
            this.actions.getClusters();
          } else {
            this.messageService.add({
              key: 'proxyToast',
              severity: 'error',
              summary: 'Error',
              detail: 'Failed to delete cluster',
              life: 3000,
            });
          }
        }

        if (
          success &&
          (operationType === OperationType.Create ||
            operationType === OperationType.Update)
        ) {
          this.actions.getClusters();
        }

        lastHandledId = operationId;
      }
    });
  }

  ngOnInit(): void {
    this.actions.getClusters();
  }

  refresh() {
    this.actions.getClusters();
  }

  openNewClusterDialog(): void {
    const ref = this.dialogService.open(CreateUpdateClusterComponent, {
      header: 'New Cluster',
      modal: true,
      width: '50vw',
      draggable: false,
      closeOnEscape: true,
      closable: true,
    });
    ref?.onClose.subscribe(() => this.actions.getClusters());
  }

  editCluster(row: ProxyCluster) {
    this.actions.setSelected(row);
    this.actions.getCluster(row.id);
    const ref = this.dialogService.open(CreateUpdateClusterComponent, {
      header: 'Edit Cluster',
      modal: true,
      width: '50vw',
      draggable: false,
      closeOnEscape: true,
      closable: true,
    });
    ref?.onClose.subscribe(() => this.actions.getClusters());
  }

  deleteCluster(row: ProxyCluster) {
    this.confirmationService.confirm({
      message: `Are you sure you want to delete the cluster "${row.name}"? This action cannot be undone.`,
      header: 'Confirm Deletion',
      icon: 'pi pi-exclamation-triangle',
      acceptButtonStyleClass: 'p-button-danger',
      rejectButtonStyleClass: 'p-button-secondary',
      accept: () => {
        this.actions.deleteCluster(row.id);
      },
    });
  }
}
