import { Tenant } from '../../domain/models';
import { UseCase } from '../../base/use-case';
import { Observable } from 'rxjs';
import { TenantsRepository } from '../../repositories';
import { inject, Injectable } from '@angular/core';

@Injectable()
export class GetTenantUseCase implements UseCase<string, Tenant> {
  private readonly tenantsRepository: TenantsRepository =
    inject(TenantsRepository);

  execute(params: string): Observable<Tenant> {
    return this.tenantsRepository.getTenant(params);
  }
}
