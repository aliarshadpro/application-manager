import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UseCase } from '../../base/use-case';
import { GroupedServicesLookup } from '../../domain/models/grouped-services-lookup';
import { LookupsRepository } from '../../repositories';

@Injectable()
export class GetGroupedServicesLookupUseCase implements UseCase<void, GroupedServicesLookup[]> {
  private readonly lookupsRepository: LookupsRepository = inject(LookupsRepository);

  execute(): Observable<GroupedServicesLookup[]> {
    return this.lookupsRepository.getGroupedServices();
  }
}