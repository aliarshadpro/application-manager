import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthorizeRepository, TenantsRepository } from '../core/repositories';
import { RolesRepository } from '../core/repositories/roles.repository';
import { UsersRepository } from '../core/repositories/users.repository';
import { SubscriptionsRepository } from '../core/repositories/subscriptions.repository';
import { TenantSubscriptionsRepository } from '../core/repositories/tenant-subscriptions.repository';
import { LookupsRepository } from '../core/repositories/lookups.repository';
import { ApplicationsRepository } from '../core/repositories/applications.repository';
import { AuthorizeRestRepository } from './repository/authorize';
import { TenantsRestRepository } from './repository/tenants';
import { RolesRestRepository } from './repository/roles/roles-rest-repository/roles.rest-repository';
import { UsersRestRepository } from './repository/users/users-rest-repository/users.rest-repository';
import { SubscriptionsRestRepository } from './repository/subscriptions';
import { TenantSubscriptionsRestRepository } from './repository/tenant-subscriptions/tenant-subscriptions-rest-repository/tenant-subscriptions.rest-repository';
import { LookupsRestRepository } from './repository/lookups';
import { ApplicationsRestRepository } from './repository/applications';
import { ProxyRepository } from '../core/repositories/proxy.repository';
import { ProxyRestRepository } from './repository/proxy';

@NgModule({
  declarations: [],
  imports: [CommonModule],
  providers: [
    { provide: AuthorizeRepository, useClass: AuthorizeRestRepository },
    { provide: TenantsRepository, useClass: TenantsRestRepository },
    { provide: RolesRepository, useClass: RolesRestRepository },
    { provide: UsersRepository, useClass: UsersRestRepository },
    { provide: SubscriptionsRepository, useClass: SubscriptionsRestRepository },
    {
      provide: TenantSubscriptionsRepository,
      useClass: TenantSubscriptionsRestRepository,
    },
    { provide: LookupsRepository, useClass: LookupsRestRepository },
    { provide: ApplicationsRepository, useClass: ApplicationsRestRepository },
    { provide: ProxyRepository, useClass: ProxyRestRepository },
  ],
})
export class DataModule {}
