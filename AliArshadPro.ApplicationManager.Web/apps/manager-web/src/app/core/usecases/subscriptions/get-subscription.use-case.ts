import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { SubscriptionPlan } from '../../domain/models';
import { SubscriptionsRepository } from '../../repositories';
import { Observable } from 'rxjs';

@Injectable()
export class GetSubscriptionUseCase
  implements UseCase<string, SubscriptionPlan>
{
  private readonly subscriptionsRepository: SubscriptionsRepository =
    inject(SubscriptionsRepository);

  execute(id: string): Observable<SubscriptionPlan> {
    return this.subscriptionsRepository.getSubscription(id);
  }
}
