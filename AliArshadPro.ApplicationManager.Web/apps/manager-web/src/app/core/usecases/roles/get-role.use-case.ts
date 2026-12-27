import { Role } from '../../domain/models';
import { UseCase } from '../../base/use-case';
import { Observable } from 'rxjs';
import { RolesRepository } from '../../repositories';
import { inject, Injectable } from '@angular/core';

@Injectable()
export class GetRoleUseCase implements UseCase<string, Role> {
  private readonly rolesRepository: RolesRepository =
    inject(RolesRepository);

  execute(params: string): Observable<Role> {
    return this.rolesRepository.getRole(params);
  }
}
