import { UseCase } from '../../base/use-case';
import { RolesRepository } from '../../repositories';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable()
export class DeleteRoleUseCase implements UseCase<string, boolean> {
  private readonly rolesRepository: RolesRepository =
    inject(RolesRepository);

  execute(roleId: string): Observable<boolean> {
    return this.rolesRepository.deleteRole(roleId);
  }
}
