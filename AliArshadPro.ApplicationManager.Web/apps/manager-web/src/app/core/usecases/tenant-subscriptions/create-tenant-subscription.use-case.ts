import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UseCase } from '../../base/use-case';
import { TenantSubscription } from '../../domain/models';
import { CreateTenantSubscriptionRequest } from '../../domain/requests/tenant-subscriptions';
import { TenantSubscriptionsRepository } from '../../repositories';

@Injectable()
export class CreateTenantSubscriptionUseCase
  implements UseCase<CreateTenantSubscriptionRequest, TenantSubscription>
{
  private readonly tenantSubscriptionsRepository: TenantSubscriptionsRepository =
    inject(TenantSubscriptionsRepository);

  execute(
    params: CreateTenantSubscriptionRequest
  ): Observable<TenantSubscription> {
    return this.tenantSubscriptionsRepository.createTenantSubscription(params);
  }
}
