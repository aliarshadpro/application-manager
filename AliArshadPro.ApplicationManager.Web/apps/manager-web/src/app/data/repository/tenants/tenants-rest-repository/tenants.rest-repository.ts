import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { TenantsRepository } from '../../../../core/repositories';
import { BasePagedRequest } from '../../../../core/domain/requests/base';
import { BasePage, Tenant } from '../../../../core/domain/models';
import {
  CreateTenantRequest,
  UpdateTenantRequest,
} from '../../../../core/domain/requests/tenants';
import { BasePagedResponse, BaseResponse } from '../../../utils/base-entities';
import {
  prepareDefaultQueryParams,
  prepareRemoteUrl,
} from '../../../utils/helper.functions';
import { TenantsRestApiUrl } from './tenants-rest.apiUrl';
import { catchError, map } from 'rxjs/operators';
import { TenantRestEntity } from './tenants-rest.entity';
import { TenantsRestRepositoryMapper } from './tenants.rest-repository-mapper';
import {
  CreateTenantRestRequestMapper,
  UpdateTenantRestRequestMapper,
} from './tenants-rest-request.mapper';

@Injectable()
export class TenantsRestRepository implements TenantsRepository {
  getTenants(request: BasePagedRequest): Observable<BasePage<Tenant>> {
    const mapper = new TenantsRestRepositoryMapper();

    return this.httpClient
      .get<BaseResponse<BasePagedResponse<TenantRestEntity>>>(
        prepareRemoteUrl(TenantsRestApiUrl.Tenants),
        {
          params: prepareDefaultQueryParams(request),
        }
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error fetching tenants:', error);
          return of(error); // Safe fallback
        }),
        map((page) => {
          const tenants = page.data.map((entity: TenantRestEntity) =>
            mapper.map(entity)
          );
          return {
            data: tenants,
            totalRecords: page.totalRecords,
          } as BasePage<Tenant>;
        })
      );
  }

  getTenant(id: string): Observable<Tenant> {
    const mapper = new TenantsRestRepositoryMapper();

    return this.httpClient
      .get<BaseResponse<TenantRestEntity>>(
        `${prepareRemoteUrl(TenantsRestApiUrl.Tenants)}/${id}`
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error fetching tenant:', error);
          return of(error); // Return an observable with a default value or handle the error as needed
        })
      )
      .pipe(map(mapper.map));
  }

  createTenant(tenant: CreateTenantRequest): Observable<boolean> {
    const requestMapper = new CreateTenantRestRequestMapper();
    const createTenantRestRequest = requestMapper.map(tenant);

    return this.httpClient
      .post<BaseResponse<TenantRestEntity>>(
        prepareRemoteUrl(TenantsRestApiUrl.Tenants),
        createTenantRestRequest
      )
      .pipe(
        map((response) => response.successful),
        catchError((error) => {
          console.error('Error creating tenant:', error);
          return of(error); // Return an observable with a default value or handle the error as needed
        })
      );
  }

  updateTenant(tenant: UpdateTenantRequest): Observable<Tenant> {
    const requestMapper = new UpdateTenantRestRequestMapper();
    const responseMapper = new TenantsRestRepositoryMapper();
    const updateTenantRestRequest = requestMapper.map(tenant);

    return this.httpClient
      .put<BaseResponse<TenantRestEntity>>(
        `${prepareRemoteUrl(TenantsRestApiUrl.Tenants)}/${tenant.id}`,
        updateTenantRestRequest
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error updating tenant:', error);
          return of(error); // Return an observable with a default value or handle the error as needed
        })
      )
      .pipe(map(responseMapper.map));
  }

  deleteTenant(id: string): Observable<boolean> {
    return this.httpClient
      .delete<BaseResponse<boolean>>(
        `${prepareRemoteUrl(TenantsRestApiUrl.Tenants)}/${id}`
      )
      .pipe(
        map((response) => response.successful),
        catchError((error) => {
          console.error('Error deleting tenant:', error);
          return of(error); // Return an observable with a default value or handle the error as needed
        })
      );
  }

  private readonly httpClient: HttpClient = inject(HttpClient);
}
