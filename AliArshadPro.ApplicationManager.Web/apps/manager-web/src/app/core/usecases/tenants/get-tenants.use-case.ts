import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { BasePagedRequest } from '../../domain/requests/base';
import { BasePage, Tenant } from '../../domain/models';
import { TenantsRepository } from '../../repositories';
import { Observable } from 'rxjs';

@Injectable()
export class GetTenantsUseCase
  implements UseCase<BasePagedRequest, BasePage<Tenant>>
{
  private readonly tenantsRepository: TenantsRepository =
    inject(TenantsRepository);

  execute(params: BasePagedRequest): Observable<BasePage<Tenant>> {
    return this.tenantsRepository.getTenants(params);
  }
}
