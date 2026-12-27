import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { RolesRepository } from '../../../../core/repositories/roles.repository';
import { BasePagedRequest } from '../../../../core/domain/requests/base';
import { BasePage, Role } from '../../../../core/domain/models';
import {
  CreateRoleRequest,
  UpdateRoleRequest,
} from '../../../../core/domain/requests/roles';
import { BasePagedResponse, BaseResponse } from '../../../utils/base-entities';
import {
  prepareDefaultQueryParams,
  prepareRemoteUrl,
} from '../../../utils/helper.functions';
import { RolesRestApiUrl } from './roles-rest.apiUrl';
import { catchError, map } from 'rxjs/operators';
import { RoleRestEntity } from './roles-rest.entity';
import { RolesRestRepositoryMapper } from './roles.rest-repository-mapper';
import {
  CreateRoleRestRequestMapper,
  UpdateRoleRestRequestMapper,
} from './roles-rest-request.mapper';

@Injectable()
export class RolesRestRepository implements RolesRepository {
  getRoles(request: BasePagedRequest): Observable<BasePage<Role>> {
    const mapper = new RolesRestRepositoryMapper();

    return this.httpClient
      .get<BaseResponse<BasePagedResponse<RoleRestEntity>>>(
        prepareRemoteUrl(RolesRestApiUrl.Roles),
        {
          params: prepareDefaultQueryParams(request),
        }
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error fetching roles:', error);
          return of(error); // Safe fallback
        }),
        map((page) => {
          const roles = page.data.map((entity: RoleRestEntity) =>
            mapper.map(entity)
          );
          return {
            data: roles,
            totalRecords: page.totalRecords,
          } as BasePage<Role>;
        })
      );
  }

  getRole(id: string): Observable<Role> {
    const mapper = new RolesRestRepositoryMapper();

    return this.httpClient
      .get<BaseResponse<RoleRestEntity>>(
        `${prepareRemoteUrl(RolesRestApiUrl.Roles)}/${id}`
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error fetching role:', error);
          return of(error); // Return an observable with a default value or handle the error as needed
        })
      )
      .pipe(map(mapper.map));
  }

  createRole(role: CreateRoleRequest): Observable<boolean> {
    const requestMapper = new CreateRoleRestRequestMapper();
    const createRoleRestRequest = requestMapper.map(role);

    return this.httpClient
      .post<BaseResponse<RoleRestEntity>>(
        prepareRemoteUrl(RolesRestApiUrl.Roles),
        createRoleRestRequest
      )
      .pipe(
        map((response) => response.successful),
        catchError((error) => {
          console.error('Error creating role:', error);
          return of(error); // Return an observable with a default value or handle the error as needed
        })
      );
  }

  updateRole(role: UpdateRoleRequest): Observable<Role> {
    const requestMapper = new UpdateRoleRestRequestMapper();
    const responseMapper = new RolesRestRepositoryMapper();
    const updateRoleRestRequest = requestMapper.map(role);

    return this.httpClient
      .put<BaseResponse<RoleRestEntity>>(
        `${prepareRemoteUrl(RolesRestApiUrl.Roles)}/${role.id}`,
        updateRoleRestRequest
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error updating role:', error);
          return of(error); // Return an observable with a default value or handle the error as needed
        })
      )
      .pipe(map(responseMapper.map));
  }

  deleteRole(id: string): Observable<boolean> {
    return this.httpClient
      .delete<BaseResponse<boolean>>(
        `${prepareRemoteUrl(RolesRestApiUrl.Roles)}/${id}`
      )
      .pipe(
        map((response) => response.successful),
        catchError((error) => {
          console.error('Error deleting role:', error);
          return of(error); // Return an observable with a default value or handle the error as needed
        })
      );
  }

  private readonly httpClient: HttpClient = inject(HttpClient);
}
