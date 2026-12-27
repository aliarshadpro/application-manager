import { CreateRoleRequest } from '../../domain/requests/roles';
import { UseCase } from '../../base/use-case';
import { Observable } from 'rxjs';
import { RolesRepository } from '../../repositories';
import { inject, Injectable } from '@angular/core';

@Injectable()
export class CreateRoleUseCase
  implements UseCase<CreateRoleRequest, boolean>
{
  private readonly rolesRepository: RolesRepository =
    inject(RolesRepository);

  execute(params: CreateRoleRequest): Observable<boolean> {
    return this.rolesRepository.createRole(params);
  }
}
