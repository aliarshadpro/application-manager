import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UseCase } from '../../base/use-case';
import { TenantSubscription } from '../../domain/models';
import { TenantSubscriptionsRepository } from '../../repositories';

@Injectable()
export class GetTenantSubscriptionUseCase
  implements UseCase<string, TenantSubscription>
{
  private readonly tenantSubscriptionsRepository: TenantSubscriptionsRepository =
    inject(TenantSubscriptionsRepository);

  execute(id: string): Observable<TenantSubscription> {
    return this.tenantSubscriptionsRepository.getTenantSubscription(id);
  }
}
