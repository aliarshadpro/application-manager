import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { SubscriptionsRepository } from '../../repositories';
import { Observable } from 'rxjs';

@Injectable()
export class DeleteSubscriptionUseCase
  implements UseCase<string, boolean>
{
  private readonly subscriptionsRepository: SubscriptionsRepository =
    inject(SubscriptionsRepository);

  execute(id: string): Observable<boolean> {
    return this.subscriptionsRepository.deleteSubscription(id);
  }
}
