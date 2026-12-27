import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UseCase } from '../../base/use-case';
import { Lookup } from '../../domain/models';
import { LookupsRepository } from '../../repositories';

@Injectable()
export class GetTenantSubscriptionsLookupUseCase
  implements UseCase<void, Lookup[]>
{
  private readonly lookupsRepository: LookupsRepository =
    inject(LookupsRepository);

  execute(): Observable<Lookup[]> {
    return this.lookupsRepository.getTenantSubscriptions();
  }
}
