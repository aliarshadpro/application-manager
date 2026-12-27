import { Component, effect, inject, model, OnDestroy, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import {
  CreateProxyCluster,
  ProxyClusterState,
  SetSelectedProxyCluster,
  UpdateProxyCluster
} from '../../state/proxy';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { InputText } from 'primeng/inputtext';
import { DynamicDialogRef } from 'primeng/dynamicdialog';
import { MessageService } from 'primeng/api';
import { Checkbox } from 'primeng/checkbox';
import { registerOperationSuccessToastEffect } from '../../utils/operation-success.effect';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-create-update-cluster',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, InputText, Checkbox],
  templateUrl: './create-update-cluster.component.html',
})
export class CreateUpdateClusterComponent implements OnInit, OnDestroy {
  private readonly ref: DynamicDialogRef = inject(DynamicDialogRef);
  private readonly messageService: MessageService = inject(MessageService);

  fb: FormBuilder = inject(FormBuilder);
  createUpdateClusterForm = model<FormGroup | null>(null);

  selector = createSelectMap({
    selected: ProxyClusterState.selected,
    operationSuccess: ProxyClusterState.operationSuccess,
    operationId: ProxyClusterState.operationId,
    loading: ProxyClusterState.loading,
  });

  actions = createDispatchMap({
    createCluster: CreateProxyCluster,
    updateCluster: UpdateProxyCluster,
    setSelected: SetSelectedProxyCluster,
  });

  constructor() {
    registerOperationSuccessToastEffect({
      loading: () => this.selector.loading(),
      operationSuccess: () => this.selector.operationSuccess(),
      operationId: () => this.selector.operationId(),
      messageService: this.messageService,
      toastKey: 'proxyToast',
      successDetail: 'Operation executed successfully',
      getSuccessDetail: () =>
        this.createUpdateClusterForm()?.get('id')?.value
          ? 'Cluster updated successfully'
          : 'Cluster created successfully',
      onSuccess: () => this.closeDialog(),
      closeDelayMs: 2000,
      life: 2000,
    });

    effect(() => {
      const selected = this.selector.selected();
      if (selected) {
        this.createUpdateClusterForm.update((value) => {
          value?.addControl('id', this.fb.control(null, [Validators.required]));
          return value;
        });
        this.createUpdateClusterForm()?.updateValueAndValidity();
        this.createUpdateClusterForm()?.patchValue({
          id: selected.id,
          name: selected.name,
          destinationAddress: selected.destinationAddress,
          swaggerPrefixPath: selected.swaggerPrefixPath,
          swaggerMetadataPath: selected.swaggerMetadataPath,
          exposeSwagger: selected.exposeSwagger,
        });
      }
    });
  }

  ngOnInit() {
    this.createUpdateClusterForm.set(
      this.fb.group({
        name: [null, [Validators.required, Validators.minLength(3)]],
        destinationAddress: [null, [Validators.required]],
        swaggerPrefixPath: [null],
        swaggerMetadataPath: [null],
        exposeSwagger: [true],
      })
    );
  }

  onCancel() {
    this.closeDialog();
  }

  onSubmit() {
    if (this.createUpdateClusterForm()?.valid) {
      const value = this.createUpdateClusterForm()?.getRawValue();
      if (value.id) {
        this.actions.updateCluster({ id: value.id, payload: value });
      } else {
        this.actions.createCluster(value);
      }
    }
  }

  closeDialog() {
    this.ref.close();
    this.ref.destroy();
  }

  ngOnDestroy() {
    this.actions.setSelected(null);
    this.createUpdateClusterForm()?.reset();
  }
}
