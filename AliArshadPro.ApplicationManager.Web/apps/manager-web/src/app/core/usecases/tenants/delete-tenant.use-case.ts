import { UseCase } from '../../base/use-case';
import { TenantsRepository } from '../../repositories';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable()
export class DeleteTenantUseCase implements UseCase<string, boolean> {
  private readonly tenantsRepository: TenantsRepository =
    inject(TenantsRepository);

  execute(tenantId: string): Observable<boolean> {
    return this.tenantsRepository.deleteTenant(tenantId);
  }
}
