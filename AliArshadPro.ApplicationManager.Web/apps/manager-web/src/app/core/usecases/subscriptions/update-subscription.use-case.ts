import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { UpdateSubscriptionRequest } from '../../domain/requests/subscriptions';
import { SubscriptionPlan } from '../../domain/models';
import { SubscriptionsRepository } from '../../repositories';
import { Observable } from 'rxjs';

@Injectable()
export class UpdateSubscriptionUseCase
  implements UseCase<UpdateSubscriptionRequest, SubscriptionPlan>
{
  private readonly subscriptionsRepository: SubscriptionsRepository =
    inject(SubscriptionsRepository);

  execute(params: UpdateSubscriptionRequest): Observable<SubscriptionPlan> {
    return this.subscriptionsRepository.updateSubscription(params);
  }
}
