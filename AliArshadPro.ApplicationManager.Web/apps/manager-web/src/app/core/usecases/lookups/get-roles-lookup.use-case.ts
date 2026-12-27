import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UseCase } from '../../base/use-case';
import { Lookup } from '../../domain/models';
import { LookupsRepository } from '../../repositories';

export interface GetRolesLookupParams {
  tenantId?: string;
}

@Injectable()
export class GetRolesLookupUseCase implements UseCase<GetRolesLookupParams, Lookup[]> {
  private readonly lookupsRepository: LookupsRepository = inject(LookupsRepository);

  execute(params: GetRolesLookupParams): Observable<Lookup[]> {
    return this.lookupsRepository.getRoles(params.tenantId);
  }
}
