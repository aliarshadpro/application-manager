import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UseCase } from '../../base/use-case';
import { TenantSubscriptionsRepository } from '../../repositories';

@Injectable()
export class DeleteTenantSubscriptionUseCase
  implements UseCase<string, boolean>
{
  private readonly tenantSubscriptionsRepository: TenantSubscriptionsRepository =
    inject(TenantSubscriptionsRepository);

  execute(id: string): Observable<boolean> {
    return this.tenantSubscriptionsRepository.deleteTenantSubscription(id);
  }
}
