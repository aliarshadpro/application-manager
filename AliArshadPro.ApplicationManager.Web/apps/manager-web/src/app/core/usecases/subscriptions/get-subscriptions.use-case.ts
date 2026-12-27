import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { BasePagedRequest } from '../../domain/requests/base';
import { BasePage, SubscriptionPlan } from '../../domain/models';
import { SubscriptionsRepository } from '../../repositories';
import { Observable } from 'rxjs';

@Injectable()
export class GetSubscriptionsUseCase
  implements UseCase<BasePagedRequest, BasePage<SubscriptionPlan>>
{
  private readonly subscriptionsRepository: SubscriptionsRepository =
    inject(SubscriptionsRepository);

  execute(params: BasePagedRequest): Observable<BasePage<SubscriptionPlan>> {
    return this.subscriptionsRepository.getSubscriptions(params);
  }
}
