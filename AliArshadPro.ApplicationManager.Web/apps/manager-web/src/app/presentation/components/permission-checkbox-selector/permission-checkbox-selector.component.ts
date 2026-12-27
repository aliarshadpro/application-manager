import {
  Component,
  computed,
  input,
  OnInit,
  signal,
  ChangeDetectionStrategy,
  effect,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, ReactiveFormsModule, ValidationErrors } from '@angular/forms';
import { Checkbox } from 'primeng/checkbox';
import { Message } from 'primeng/message';
import { Panel } from 'primeng/panel';
import { Fieldset } from 'primeng/fieldset';
import { Button } from 'primeng/button';
import { Badge } from 'primeng/badge';
import { Tooltip } from 'primeng/tooltip';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import { GetGroupedPermissionsLookup, LookupState } from '../../state/lookup';
import { PrimeTemplate } from 'primeng/api';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-permission-checkbox-selector',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    Checkbox,
    Message,
    Panel,
    Fieldset,
    Button,
    Badge,
    Tooltip,
    PrimeTemplate,
  ],
  templateUrl: './permission-checkbox-selector.component.html',
  styles: `
    :host {
      display: block;
    }
    .permission-search {
      position: sticky;
      top: 0;
      z-index: 10;
      background: white;
      border-bottom: 1px solid #e5e7eb;
      margin-bottom: 1rem;
    }
    .http-verb-badge {
      min-width: 45px;
      text-align: center;
      font-size: 0.75rem;
      font-weight: bold;
    }
    .permission-item {
      transition: all 0.2s ease;
    }
    .permission-item:hover {
      background-color: #f9fafb;
      border-radius: 4px;
    }
    .permission-app-panel ::ng-deep .p-panel-header {
      background: #f8fafc;
      border-bottom: 2px solid #e2e8f0;
    }
    .permission-service-fieldset ::ng-deep .p-fieldset-legend {
      background: #ffffff;
      border: 1px solid #d1d5db;
      padding: 0.5rem 1rem;
    }
    .permission-service-fieldset ::ng-deep .p-fieldset-content {
      padding: 1rem;
    }
  `,
})
export class PermissionCheckboxSelectorComponent implements OnInit {
  // Inputs
  control = input.required<FormControl<string[]>>();
  label = input<string>('Permissions');
  disabled = input<boolean>(false);
  showValidationErrors = input<boolean>(true);
  styleClass = input<string | null>(null);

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

  // Local state
  searchTerm = signal('');
  expandedApplications = signal<Set<string>>(new Set());
  expandedServices = signal<Set<string>>(new Set());

  // Computed properties
  isControlInvalid = computed(() => {
    const control = this.control();
    return control.invalid && control.touched;
  });

  validationErrors = computed((): ValidationErrors | null => {
    const control = this.control();
    if (!control.invalid || !control.touched) {
      return null;
    }
    return control.errors;
  });

  private readonly syncDisabled = effect(() => {
    const control = this.control();
    const shouldDisable = this.disabled();

    if (shouldDisable && !control.disabled) {
      control.disable({ emitEvent: false });
    } else if (!shouldDisable && control.disabled) {
      control.enable({ emitEvent: false });
    }
  });

  // Filtered permissions based on search term
  filteredGroupedPermissions = computed(() => {
    const groupedPermissions = this.selectors.groupedPermissions();
    const searchTerm = this.searchTerm().toLowerCase().trim();

    if (!searchTerm) {
      return groupedPermissions;
    }

    return (
      groupedPermissions
        ?.map((app) => ({
          ...app,
          services:
            app.services
              ?.map((service) => ({
                ...service,
                permissions:
                  service.permissions?.filter(
                    (permission) =>
                      permission.name.toLowerCase().includes(searchTerm) ||
                      permission.value.toLowerCase().includes(searchTerm) ||
                      permission.apiEndpoint
                        .toLowerCase()
                        .includes(searchTerm) ||
                      this.getHttpVerbName(permission.httpVerb)
                        .toLowerCase()
                        .includes(searchTerm)
                  ) || [],
              }))
              .filter((service) => service.permissions.length > 0) || [],
        }))
        .filter((app) => app.services.length > 0) || []
    );
  });

  // Get selected count per application
  getSelectedCountForApp = computed(() => {
    const selectedValues = this.control().value || [];
    const groupedPermissions = this.selectors.groupedPermissions();

    const countMap = new Map<string, { selected: number; total: number }>();

    for (const app of groupedPermissions) {
      let appSelectedCount = 0;
      let appTotalCount = 0;

      for (const service of app.services) {
        for (const permission of service.permissions) {
          appTotalCount++;
          if (selectedValues.includes(permission.id)) {
            appSelectedCount++;
          }
        }
      }

      countMap.set(app.applicationId, {
        selected: appSelectedCount,
        total: appTotalCount,
      });
    }

    return countMap;
  });

  // Get selected count per service
  getSelectedCountForService = computed(() => {
    const selectedValues = this.control().value || [];
    const groupedPermissions = this.selectors.groupedPermissions();

    const countMap = new Map<string, { selected: number; total: number }>();

    for (const app of groupedPermissions) {
      for (const service of app.services) {
        let serviceSelectedCount = 0;
        const serviceTotalCount = service.permissions?.length || 0;

        for (const permission of service.permissions) {
          if (selectedValues.includes(permission.id)) {
            serviceSelectedCount++;
          }
        }

        countMap.set(service.serviceId, {
          selected: serviceSelectedCount,
          total: serviceTotalCount,
        });
      }
    }

    return countMap;
  });

  ngOnInit() {
    // Load grouped permissions when component initializes
    this.actions.getGroupedPermissions({
      shouldIncludeManager: this.selectors.shouldIncludeManager(),
    });

    // Initially expand all applications and services
    const groupedPermissions = this.selectors.groupedPermissions();
    if (groupedPermissions?.length) {
      const allAppIds = new Set(
        groupedPermissions.map((app) => app.applicationId)
      );
      const allServiceIds = new Set(
        groupedPermissions.flatMap(
          (app) => app.services?.map((service) => service.serviceId) || []
        )
      );
      this.expandedApplications.set(allAppIds);
      this.expandedServices.set(allServiceIds);
    }
  }

  generateCheckboxId(
    applicationName: string,
    serviceName: string,
    index: number
  ): string {
    return `${applicationName}-${serviceName}-${index + 1}`;
  }

  // Search functionality
  onSearchChange(value: string): void {
    this.searchTerm.set(value);
  }

  clearSearch(): void {
    this.searchTerm.set('');
  }

  // Toggle expansion states
  toggleApplication(applicationId: string): void {
    const expanded = this.expandedApplications();
    const newExpanded = new Set(expanded);

    if (newExpanded.has(applicationId)) {
      newExpanded.delete(applicationId);
    } else {
      newExpanded.add(applicationId);
    }

    this.expandedApplications.set(newExpanded);
  }

  toggleService(serviceId: string): void {
    const expanded = this.expandedServices();
    const newExpanded = new Set(expanded);

    if (newExpanded.has(serviceId)) {
      newExpanded.delete(serviceId);
    } else {
      newExpanded.add(serviceId);
    }

    this.expandedServices.set(newExpanded);
  }

  // Bulk selection methods
  toggleAllPermissionsForApp(applicationId: string): void {
    const app = this.selectors
      .groupedPermissions()
      ?.find((a) => a.applicationId === applicationId);
    if (!app) return;

    const currentValues = this.control().value || [];
    const appPermissionIds =
      app.services?.flatMap(
        (service) => service.permissions?.map((p) => p.id) || []
      ) || [];

    const counts = this.getSelectedCountForApp().get(applicationId);
    const shouldSelectAll = !counts || counts.selected < counts.total;

    let newValues: string[];

    if (shouldSelectAll) {
      // Add all app permissions
      newValues = [...new Set([...currentValues, ...appPermissionIds])];
    } else {
      // Remove all app permissions
      newValues = currentValues.filter((id) => !appPermissionIds.includes(id));
    }

    this.control().setValue(newValues);
    this.control().markAsTouched();
  }

  toggleAllPermissionsForService(
    applicationId: string,
    serviceId: string
  ): void {
    const app = this.selectors
      .groupedPermissions()
      ?.find((a) => a.applicationId === applicationId);
    const service = app?.services?.find((s) => s.serviceId === serviceId);
    if (!service) return;

    const currentValues = this.control().value || [];
    const servicePermissionIds = service.permissions?.map((p) => p.id) || [];

    const counts = this.getSelectedCountForService().get(serviceId);
    const shouldSelectAll = !counts || counts.selected < counts.total;

    let newValues: string[];

    if (shouldSelectAll) {
      // Add all service permissions
      newValues = [...new Set([...currentValues, ...servicePermissionIds])];
    } else {
      // Remove all service permissions
      newValues = currentValues.filter(
        (id) => !servicePermissionIds.includes(id)
      );
    }

    this.control().setValue(newValues);
    this.control().markAsTouched();
  }

  // Utility methods
  getHttpVerbName(httpVerb: number): string {
    const verbMap: { [key: number]: string } = {
      0: 'GET',
      1: 'POST',
      2: 'PUT',
      3: 'DELETE',
      4: 'PATCH',
      5: 'HEAD',
      6: 'OPTIONS',
    };
    return verbMap[httpVerb] || 'UNKNOWN';
  }

  getHttpVerbClass(httpVerb: number): string {
    const classMap: { [key: number]: string } = {
      0: 'p-badge-info', // GET - blue
      1: 'p-badge-success', // POST - green
      2: 'p-badge-warning', // PUT - orange
      3: 'p-badge-danger', // DELETE - red
      4: 'p-badge-help', // PATCH - purple
      5: 'p-badge-secondary', // HEAD - gray
      6: 'p-badge-secondary', // OPTIONS - gray
    };
    return classMap[httpVerb] || 'p-badge-secondary';
  }

  isApplicationExpanded(applicationId: string): boolean {
    return this.expandedApplications().has(applicationId);
  }

  isServiceExpanded(serviceId: string): boolean {
    return this.expandedServices().has(serviceId);
  }
}
