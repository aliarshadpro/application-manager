import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UseCase } from '../../base/use-case';
import { Lookup } from '../../domain/models';
import { LookupsRepository } from '../../repositories';

export interface GetServicesLookupParams {
  applicationId?: string;
}

@Injectable()
export class GetServicesLookupUseCase implements UseCase<GetServicesLookupParams, Lookup[]> {
  private readonly lookupsRepository: LookupsRepository = inject(LookupsRepository);

  execute(params: GetServicesLookupParams): Observable<Lookup[]> {
    return this.lookupsRepository.getServices(params.applicationId);
  }
}
