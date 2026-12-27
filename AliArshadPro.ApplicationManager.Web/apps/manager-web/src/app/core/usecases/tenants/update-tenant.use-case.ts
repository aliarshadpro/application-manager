import { UseCase } from '../../base/use-case';
import { UpdateTenantRequest } from '../../domain/requests/tenants';
import { Tenant } from '../../domain/models';
import { TenantsRepository } from '../../repositories';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable()
export class UpdateTenantUseCase implements UseCase<UpdateTenantRequest, Tenant> {
  private readonly tenantsRepository: TenantsRepository = inject(TenantsRepository);

  execute(params: UpdateTenantRequest): Observable<Tenant> {
    return this.tenantsRepository.updateTenant(params);
  }
}
