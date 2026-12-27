import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UseCase } from '../../base/use-case';
import { Lookup } from '../../domain/models';
import { LookupsRepository } from '../../repositories';

export interface GetPermissionsLookupParams {
  serviceId?: string;
}

@Injectable()
export class GetPermissionsLookupUseCase implements UseCase<GetPermissionsLookupParams, Lookup[]> {
  private readonly lookupsRepository: LookupsRepository = inject(LookupsRepository);

  execute(params: GetPermissionsLookupParams): Observable<Lookup[]> {
    return this.lookupsRepository.getPermissions(params.serviceId);
  }
}
