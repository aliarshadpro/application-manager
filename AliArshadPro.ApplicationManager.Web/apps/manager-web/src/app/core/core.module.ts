import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GetAccessTokenUseCase } from './usecases/authorize';
import {
  CreateTenantUseCase,
  DeleteTenantUseCase,
  GetTenantsUseCase,
  GetTenantUseCase,
  UpdateTenantUseCase,
} from './usecases/tenants';
import {
  CreateRoleUseCase,
  DeleteRoleUseCase,
  GetRolesUseCase,
  GetRoleUseCase,
  UpdateRoleUseCase,
} from './usecases/roles';
import {
  CreateUserUseCase,
  DeleteUserUseCase,
  GetUserProfileUseCase,
  GetUsersUseCase,
  GetUserUseCase,
  UpdateUserUseCase,
} from './usecases/users';
import {
  CreateSubscriptionUseCase,
  DeleteSubscriptionUseCase,
  GetSubscriptionsUseCase,
  GetSubscriptionUseCase,
  UpdateSubscriptionUseCase,
} from './usecases/subscriptions';
import {
  CreateTenantSubscriptionUseCase,
  DeleteTenantSubscriptionUseCase,
  GetTenantSubscriptionsUseCase,
  GetTenantSubscriptionUseCase,
  UpdateTenantSubscriptionUseCase,
} from './usecases/tenant-subscriptions';
import {
  CreateApplicationUseCase,
  DeleteApplicationUseCase,
  GetApplicationsUseCase,
  GetApplicationUseCase,
  UpdateApplicationUseCase,
} from './usecases/applications';
import {
  GetApplicationsLookupUseCase,
  GetGroupedPermissionsLookupUseCase,
  GetGroupedServicesLookupUseCase,
  GetPermissionsLookupUseCase,
  GetRolesLookupUseCase,
  GetServicesLookupUseCase,
  GetSubscriptionPlansLookupUseCase,
  GetTenantSubscriptionsLookupUseCase,
  GetTenantsLookupUseCase,
} from './usecases/lookups';
import {
  CreateClusterUseCase,
  DeleteClusterUseCase,
  GetClusterUseCase,
  ListClustersUseCase,
  ListRoutesUseCase,
  UpdateClusterUseCase,
} from './usecases/proxy';

@NgModule({
  declarations: [],
  imports: [CommonModule],
  providers: [
    GetAccessTokenUseCase,
    CreateTenantUseCase,
    GetTenantsUseCase,
    GetTenantUseCase,
    UpdateTenantUseCase,
    DeleteTenantUseCase,
    CreateRoleUseCase,
    GetRolesUseCase,
    GetRoleUseCase,
    UpdateRoleUseCase,
    DeleteRoleUseCase,
    CreateUserUseCase,
    GetUsersUseCase,
    GetUserUseCase,
    UpdateUserUseCase,
    DeleteUserUseCase,
    CreateSubscriptionUseCase,
    GetSubscriptionsUseCase,
    GetSubscriptionUseCase,
    UpdateSubscriptionUseCase,
    DeleteSubscriptionUseCase,
    GetTenantSubscriptionsUseCase,
    GetTenantSubscriptionUseCase,
    CreateTenantSubscriptionUseCase,
    UpdateTenantSubscriptionUseCase,
    DeleteTenantSubscriptionUseCase,
    CreateApplicationUseCase,
    GetApplicationsUseCase,
    GetApplicationUseCase,
    UpdateApplicationUseCase,
    DeleteApplicationUseCase,
    GetTenantsLookupUseCase,
    GetRolesLookupUseCase,
    GetPermissionsLookupUseCase,
    GetApplicationsLookupUseCase,
    GetServicesLookupUseCase,
    GetSubscriptionPlansLookupUseCase,
    GetTenantSubscriptionsLookupUseCase,
    GetUserProfileUseCase,
    GetGroupedPermissionsLookupUseCase,
    GetGroupedServicesLookupUseCase,
    ListClustersUseCase,
    ListRoutesUseCase,
    CreateClusterUseCase,
    GetClusterUseCase,
    UpdateClusterUseCase,
    DeleteClusterUseCase,
  ],
})
export class CoreModule {}
