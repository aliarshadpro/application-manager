import { CreateTenantRequest } from '../../domain/requests/tenants';
import { UseCase } from '../../base/use-case';
import { Observable } from 'rxjs';
import { TenantsRepository } from '../../repositories';
import { inject, Injectable } from '@angular/core';

@Injectable()
export class CreateTenantUseCase
  implements UseCase<CreateTenantRequest, boolean>
{
  private readonly tenantsRepository: TenantsRepository =
    inject(TenantsRepository);

  execute(params: CreateTenantRequest): Observable<boolean> {
    return this.tenantsRepository.createTenant(params);
  }
}
