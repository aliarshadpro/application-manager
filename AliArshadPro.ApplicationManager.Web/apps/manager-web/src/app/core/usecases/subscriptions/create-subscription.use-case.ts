import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { CreateSubscriptionRequest } from '../../domain/requests/subscriptions';
import { SubscriptionsRepository } from '../../repositories';
import { Observable } from 'rxjs';

@Injectable()
export class CreateSubscriptionUseCase
  implements UseCase<CreateSubscriptionRequest, boolean>
{
  private readonly subscriptionsRepository: SubscriptionsRepository =
    inject(SubscriptionsRepository);

  execute(params: CreateSubscriptionRequest): Observable<boolean> {
    return this.subscriptionsRepository.createSubscription(params);
  }
}
