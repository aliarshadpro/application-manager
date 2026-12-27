import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UseCase } from '../../base/use-case';
import { TenantSubscription } from '../../domain/models';
import { UpdateTenantSubscriptionRequest } from '../../domain/requests/tenant-subscriptions';
import { TenantSubscriptionsRepository } from '../../repositories';

@Injectable()
export class UpdateTenantSubscriptionUseCase
  implements UseCase<UpdateTenantSubscriptionRequest, TenantSubscription>
{
  private readonly tenantSubscriptionsRepository: TenantSubscriptionsRepository =
    inject(TenantSubscriptionsRepository);

  execute(
    params: UpdateTenantSubscriptionRequest
  ): Observable<TenantSubscription> {
    return this.tenantSubscriptionsRepository.updateTenantSubscription(params);
  }
}
