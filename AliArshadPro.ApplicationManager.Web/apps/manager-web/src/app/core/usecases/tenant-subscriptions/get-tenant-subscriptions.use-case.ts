import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UseCase } from '../../base/use-case';
import { BasePagedRequest } from '../../domain/requests/base';
import { BasePage, TenantSubscription } from '../../domain/models';
import { TenantSubscriptionsRepository } from '../../repositories';

@Injectable()
export class GetTenantSubscriptionsUseCase
  implements UseCase<BasePagedRequest, BasePage<TenantSubscription>>
{
  private readonly tenantSubscriptionsRepository: TenantSubscriptionsRepository =
    inject(TenantSubscriptionsRepository);

  execute(params: BasePagedRequest): Observable<BasePage<TenantSubscription>> {
    return this.tenantSubscriptionsRepository.getTenantSubscriptions(params);
  }
}
