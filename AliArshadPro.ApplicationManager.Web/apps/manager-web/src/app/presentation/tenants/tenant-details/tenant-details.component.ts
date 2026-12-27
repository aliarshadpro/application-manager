import { Component, computed, inject, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Tab, TabList, TabPanel, TabPanels, Tabs } from 'primeng/tabs';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import { SetCurrentTenant, TenantState } from '../../state/tenant';
import { UsersComponent } from '../../users/users.component';
import { RolesComponent } from '../../roles/roles.component';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-tenant-details',
  standalone: true,
  imports: [
    CommonModule,
    Tabs,
    TabList,
    TabPanels,
    Tab,
    TabPanel,
    UsersComponent,
    RolesComponent,
  ],
  templateUrl: './tenant-details.component.html',
})
export class TenantDetailsComponent implements OnInit {
  tenantId!: string;
  tenantName = '';

  selectors = createSelectMap({
    currentTenant: TenantState.currentTenant,
    selectedTenant: TenantState.selectedTenant,
  });
  // Get tenant name from state or route
  displayTenantName = computed(() => {
    const currentTenant = this.selectors.currentTenant();
    if (currentTenant) {
      return currentTenant.organizationName;
    }
    return this.tenantName;
  });
  private readonly actions = createDispatchMap({
    setCurrentTenant: SetCurrentTenant,
  });
  private readonly route = inject(ActivatedRoute);

  ngOnInit(): void {
    this.tenantId = this.route.snapshot.paramMap.get('id') || '';
    this.tenantName = decodeURIComponent(
      this.route.snapshot.paramMap.get('name') || 'Tenant'
    );

    // If we don't have a current tenant in state but have route params,
    // we could fetch the tenant details from API here
    const currentTenant = this.selectors.currentTenant();
    if (!currentTenant && this.tenantId) {
      console.error(
        'No current tenant in state, should fetch tenant details for ID:',
        this.tenantId
      );
      // TODO: Dispatch action to load tenant details from API if needed
    }
  }
}
