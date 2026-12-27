import { UseCase } from '../../base/use-case';
import { UpdateRoleRequest } from '../../domain/requests/roles';
import { Role } from '../../domain/models';
import { RolesRepository } from '../../repositories';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable()
export class UpdateRoleUseCase implements UseCase<UpdateRoleRequest, Role> {
  private readonly rolesRepository: RolesRepository = inject(RolesRepository);

  execute(params: UpdateRoleRequest): Observable<Role> {
    return this.rolesRepository.updateRole(params);
  }
}
