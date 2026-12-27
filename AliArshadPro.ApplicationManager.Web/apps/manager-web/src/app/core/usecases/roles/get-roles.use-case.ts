import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { BasePagedRequest } from '../../domain/requests/base';
import { BasePage, Role } from '../../domain/models';
import { RolesRepository } from '../../repositories';
import { Observable } from 'rxjs';

@Injectable()
export class GetRolesUseCase
  implements UseCase<BasePagedRequest, BasePage<Role>>
{
  private readonly rolesRepository: RolesRepository =
    inject(RolesRepository);

  execute(params: BasePagedRequest): Observable<BasePage<Role>> {
    return this.rolesRepository.getRoles(params);
  }
}
