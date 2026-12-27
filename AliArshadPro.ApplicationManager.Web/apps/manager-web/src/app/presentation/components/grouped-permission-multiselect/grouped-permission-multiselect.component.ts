import { Component, computed, input, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MultiSelect } from 'primeng/multiselect';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import { GetGroupedPermissionsLookup, LookupState } from '../../state/lookup';
import { PermissionLookup } from '../../../core/domain/models';
import { PrimeTemplate } from 'primeng/api';

interface GroupedPermissionOption {
  id: string;
  name: string;
  value: string;
  applicationName: string;
  serviceName: string;
  group: string; // "Application Name › Service Name"
}

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-grouped-permission-multiselect',
  imports: [CommonModule, ReactiveFormsModule, MultiSelect, PrimeTemplate],
  template: `
    <p-multiSelect
      [formControl]="control()"
      [options]="groupedPermissions()"
      optionLabel="name"
      optionValue="id"
      optionGroupLabel="group"
      optionGroupChildren="permissions"
      [placeholder]="placeholder() || 'Select permissions'"
      [filter]="true"
      filterBy="name"
      [showToggleAll]="showToggleAll()"
      [disabled]="disabled()"
      [loading]="selectors.loading()"
      class="w-full"
      display="chip"
      [maxSelectedLabels]="maxSelectedLabels()"
      selectedItemsLabel="{0} permissions selected"
    >
      <ng-template pTemplate="group" let-group>
        <div class="font-semibold text-sm text-primary">{{ group.group }}</div>
      </ng-template>

      <ng-template pTemplate="item" let-option>
        <div class="flex flex-col">
          <span class="font-medium">{{ option.name }}</span>
          <span class="text-xs text-gray-500">{{ option.value }}</span>
        </div>
      </ng-template>
    </p-multiSelect>
  `,
  styles: `
    :host {
      display: block;
    }

    ::ng-deep .p-multiselect-token {
      background: var(--primary-color);
      color: var(--primary-color-text);
    }

    ::ng-deep .p-multiselect-header {
      padding: 0.75rem;
    }

    ::ng-deep .p-multiselect-item {
      padding: 0.5rem 0.75rem;
    }

    ::ng-deep .p-multiselect-item-group {
      background: var(--surface-100);
      font-weight: 600;
      padding: 0.75rem;
      border-bottom: 1px solid var(--surface-200);
    }
  `,
})
export class GroupedPermissionMultiselectComponent implements OnInit {
  // Inputs
  control = input.required<FormControl<string[]>>();
  placeholder = input<string>();
  disabled = input<boolean>(false);
  showToggleAll = input<boolean>(true);
  maxSelectedLabels = input<number>(3);

  // State selectors
  selectors = createSelectMap({
    groupedPermissions: LookupState.groupedPermissions,
    shouldIncludeManager: LookupState.shouldIncludeManager,
    loading: LookupState.loading,
  });

  // Actions
  actions = createDispatchMap({
    getGroupedPermissions: GetGroupedPermissionsLookup,
  });

  // Internal state
  private readonly groupedPermissionsData = computed(
    () => this.selectors.groupedPermissions() ?? []
  );

  // Computed grouped permissions for PrimeNG MultiSelect
  groupedPermissions = computed(() => {
    const groupedData = this.groupedPermissionsData();
    const groups: { group: string; permissions: GroupedPermissionOption[] }[] =
      [];

    for (const appGroup of groupedData) {
      for (const service of appGroup.services) {
        if (service.permissions && service.permissions.length > 0) {
          const groupLabel = `${appGroup.applicationName} › ${service.serviceName}`;

          const permissionOptions: GroupedPermissionOption[] =
            service.permissions.map((permission: PermissionLookup) => ({
              id: permission.id,
              name: permission.name,
              value: permission.value,
              applicationName: appGroup.applicationName,
              serviceName: service.serviceName,
              group: groupLabel,
            }));

          groups.push({
            group: groupLabel,
            permissions: permissionOptions,
          });
        }
      }
    }

    return groups;
  });

  ngOnInit() {
    // Load grouped permissions when component initializes
    this.loadGroupedPermissions();
  }

  private loadGroupedPermissions() {
    // Load grouped permissions from the dedicated API endpoint
    this.actions.getGroupedPermissions({
      shouldIncludeManager: this.selectors.shouldIncludeManager(),
    });
  }
}
