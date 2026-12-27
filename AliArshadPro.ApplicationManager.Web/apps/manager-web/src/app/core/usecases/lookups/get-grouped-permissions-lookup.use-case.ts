import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UseCase } from '../../base/use-case';
import { LookupsRepository } from '../../repositories';
import { GroupedPermissionsLookup } from '../../domain/models';

@Injectable()
export class GetGroupedPermissionsLookupUseCase
  implements UseCase<boolean, GroupedPermissionsLookup[]>
{
  private readonly lookupsRepository: LookupsRepository =
    inject(LookupsRepository);

  execute(
    shouldIncludeManager: boolean
  ): Observable<GroupedPermissionsLookup[]> {
    return this.lookupsRepository.getGroupedPermissions(shouldIncludeManager);
  }
}
