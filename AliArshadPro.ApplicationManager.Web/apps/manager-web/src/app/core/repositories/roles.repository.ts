import { BasePagedRequest } from '../domain/requests/base';
import { BasePage, Role } from '../domain/models';
import { Observable } from 'rxjs';
import { CreateRoleRequest, UpdateRoleRequest } from '../domain/requests/roles';

export abstract class RolesRepository {
  abstract getRoles(request: BasePagedRequest): Observable<BasePage<Role>>;

  abstract getRole(id: string): Observable<Role>;

  abstract createRole(role: CreateRoleRequest): Observable<boolean>;

  abstract updateRole(role: UpdateRoleRequest): Observable<Role>;

  abstract deleteRole(id: string): Observable<boolean>;
}
