import { Component, effect, inject, model, OnDestroy, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import {
  ApplicationState,
  CreateApplication,
  SetSelectedApplication,
  UpdateApplication
} from '../../state/application';
import { Button } from 'primeng/button';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { InputText } from 'primeng/inputtext';
import { Message } from 'primeng/message';
import { Ripple } from 'primeng/ripple';
import { DynamicDialogRef } from 'primeng/dynamicdialog';
import { MessageService } from 'primeng/api';
import { Select } from 'primeng/select';
import { Card } from 'primeng/card';
import { Divider } from 'primeng/divider';
import { HttpVerb } from '../../../core/domain/enums/http-verb.enum';
import { registerOperationSuccessToastEffect } from '../../utils/operation-success.effect';

type PermissionLike = {
  name?: string;
  value?: string;
  apiEndpoint?: string;
  httpVerb?: HttpVerb;
};

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-create-update-application',
  imports: [
    CommonModule,
    Button,
    ReactiveFormsModule,
    InputText,
    Message,
    Ripple,
    Select,
    Card,
    Divider,
  ],
  templateUrl: './create-update-application.component.html',
  styles: `
    :host {
      display: block;
      max-height: 85vh;
      overflow-y: auto;
    }

    .space-y-3 > * + * {
      margin-top: 0.75rem;
    }

    .space-y-4 > * + * {
      margin-top: 1rem;
    }

    .space-y-6 > * + * {
      margin-top: 1.5rem;
    }

    .permission-card {
      background: #f8fafc;
      border: 1px solid #e2e8f0;
      border-radius: 8px;
      transition: all 0.2s ease;
    }

    .permission-card:hover {
      box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1);
    }

    .service-card {
      border: 1px solid #e5e7eb;
      border-radius: 12px;
    }
  `,
})
export class CreateUpdateApplicationComponent implements OnInit, OnDestroy {
  fb: FormBuilder = inject(FormBuilder);
  createUpdateApplicationForm = model<FormGroup | null>(null);
  httpVerbOptions = [
    { label: 'GET', value: HttpVerb.Get },
    { label: 'POST', value: HttpVerb.Post },
    { label: 'PUT', value: HttpVerb.Put },
    { label: 'DELETE', value: HttpVerb.Delete },
    { label: 'PATCH', value: HttpVerb.Patch },
    { label: 'HEAD', value: HttpVerb.Head },
    { label: 'OPTIONS', value: HttpVerb.Options },
  ];
  selector = createSelectMap({
    selectedApplication: ApplicationState.selectedApplication,
    operationSuccess: ApplicationState.operationSuccess,
    operationId: ApplicationState.operationId,
    loading: ApplicationState.loading,
    error: ApplicationState.error,
  });
  actions = createDispatchMap({
    createApplication: CreateApplication,
    updateApplication: UpdateApplication,
    setSelectedApplication: SetSelectedApplication,
  });
  private readonly ref: DynamicDialogRef = inject(DynamicDialogRef);
  private readonly messageService: MessageService = inject(MessageService);

  constructor() {
    registerOperationSuccessToastEffect({
      loading: () => this.selector.loading(),
      operationSuccess: () => this.selector.operationSuccess(),
      operationId: () => this.selector.operationId(),
      messageService: this.messageService,
      toastKey: 'applicationsToast',
      successDetail: 'Operation executed successfully',
      getSuccessDetail: () =>
        this.createUpdateApplicationForm()?.get('id')?.value
          ? 'Application updated successfully'
          : 'Application created successfully',
      onSuccess: () => this.closeApplicationDialog(),
      closeDelayMs: 3000,
    });

    effect(() => {
      if (
        this.selector.selectedApplication() &&
        this.createUpdateApplicationForm()
      ) {
        const application = this.selector.selectedApplication();
        this.createUpdateApplicationForm.update((value) => {
          value?.addControl('id', this.fb.control(null, [Validators.required]));
          return value;
        });
        this.createUpdateApplicationForm()?.updateValueAndValidity();

        // Populate form with existing application data
        this.createUpdateApplicationForm()?.patchValue({
          id: application?.id,
          title: application?.title,
        });

        // Clear and populate services
        const servicesArray = this.getServicesArray();
        servicesArray.clear();

        if (application?.services && application.services.length > 0) {
          application.services.forEach((service) => {
            const serviceGroup = this.createServiceGroup();
            serviceGroup.patchValue({
              title: service.title,
            });

            // Add permissions for this service
            const permissionsArray = serviceGroup.get(
              'permissions'
            ) as FormArray;
            if (service.permissions && service.permissions.length > 0) {
              service.permissions.forEach((permission: PermissionLike) => {
                const permissionGroup = this.createPermissionGroup();
                permissionGroup.patchValue({
                  name: permission.name || '',
                  value: permission.value || '',
                  apiEndpoint: permission.apiEndpoint || '',
                  httpVerb: permission.httpVerb || HttpVerb.Get,
                });
                permissionsArray.push(permissionGroup);
              });
            }

            servicesArray.push(serviceGroup);
          });
        }
      }
    });
  }

  ngOnInit() {
    this.createUpdateApplicationForm.set(
      this.fb.group({
        title: [
          null,
          [
            Validators.required,
            Validators.minLength(3),
            Validators.pattern('^[A-Za-z0-9\\s]+$'),
          ],
        ],
        services: this.fb.array([]),
      })
    );
  }

  onCancelCreateUpdateApplication() {
    this.closeApplicationDialog();
  }

  getServicesArray(): FormArray {
    return this.createUpdateApplicationForm()?.get('services') as FormArray;
  }

  createServiceGroup(): FormGroup {
    return this.fb.group({
      title: ['', [Validators.required, Validators.minLength(2)]],
      permissions: this.fb.array([]),
    });
  }

  createPermissionGroup(): FormGroup {
    return this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2)]],
      value: ['', [Validators.required]],
      apiEndpoint: ['', [Validators.required]],
      httpVerb: [HttpVerb.Get, [Validators.required]],
    });
  }

  addService() {
    const servicesArray = this.getServicesArray();
    servicesArray.push(this.createServiceGroup());
  }

  removeService(index: number) {
    const servicesArray = this.getServicesArray();
    servicesArray.removeAt(index);
  }

  getPermissionsArray(serviceIndex: number): FormArray {
    const servicesArray = this.getServicesArray();
    const serviceGroup = servicesArray.at(serviceIndex) as FormGroup;
    return serviceGroup.get('permissions') as FormArray;
  }

  addPermission(serviceIndex: number) {
    const permissionsArray = this.getPermissionsArray(serviceIndex);
    permissionsArray.push(this.createPermissionGroup());
  }

  removePermission(serviceIndex: number, permissionIndex: number) {
    const permissionsArray = this.getPermissionsArray(serviceIndex);
    permissionsArray.removeAt(permissionIndex);
  }

  onSubmitCreateUpdateApplication() {
    if (this.createUpdateApplicationForm()?.valid) {
      const applicationData = this.createUpdateApplicationForm()?.getRawValue();
      if (applicationData.id) {
        this.actions.updateApplication(applicationData);
      } else {
        this.actions.createApplication(applicationData);
      }
    } else {
      console.error('Form is invalid');
      const form = this.createUpdateApplicationForm();
      if (form) {
        this.markFormGroupTouched(form);
      }
    }
  }

  closeApplicationDialog() {
    this.ref.close();
    this.ref.destroy();
  }

  ngOnDestroy() {
    this.actions.setSelectedApplication(null);
  }

  private markFormGroupTouched(formGroup: FormGroup) {
    Object.keys(formGroup.controls).forEach((key) => {
      const control = formGroup.get(key);
      control?.markAsTouched();

      if (control instanceof FormGroup) {
        this.markFormGroupTouched(control);
      } else if (control instanceof FormArray) {
        control.controls.forEach((arrayControl) => {
          if (arrayControl instanceof FormGroup) {
            this.markFormGroupTouched(arrayControl);
          }
        });
      }
    });
  }
}
