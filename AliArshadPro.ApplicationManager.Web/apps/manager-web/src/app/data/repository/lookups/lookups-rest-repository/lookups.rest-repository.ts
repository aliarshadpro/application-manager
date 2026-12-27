import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { LookupsRepository } from '../../../../core/repositories';
import {
  GroupedPermissionsLookup,
  Lookup,
} from '../../../../core/domain/models';
import { GroupedServicesLookup } from '../../../../core/domain/models/grouped-services-lookup';
import { BaseResponse } from '../../../utils/base-entities';
import { prepareRemoteUrl } from '../../../utils/helper.functions';
import { LookupsRestApiUrl } from './lookups-rest.apiUrl';
import {
  GroupedPermissionsLookupRestEntity,
  GroupedServicesLookupRestEntity,
  LookupRestEntity,
} from './lookups-rest.entity';
import {
  GroupedPermissionsLookupRestRepositoryMapper,
  GroupedServicesLookupRestRepositoryMapper,
  LookupsRestRepositoryMapper,
} from './lookups.rest-repository-mapper';

@Injectable()
export class LookupsRestRepository implements LookupsRepository {
  private readonly httpClient: HttpClient = inject(HttpClient);
  private readonly mapper = new LookupsRestRepositoryMapper();
  private readonly groupedPermissionsMapper =
    new GroupedPermissionsLookupRestRepositoryMapper();
  private readonly groupedServicesMapper =
    new GroupedServicesLookupRestRepositoryMapper();

  getTenants(): Observable<Lookup[]> {
    return this.httpClient
      .get<BaseResponse<LookupRestEntity[]>>(
        prepareRemoteUrl(LookupsRestApiUrl.Tenants)
      )
      .pipe(
        map(
          (response) =>
            response.result?.map((entity) => this.mapper.map(entity)) || []
        ),
        catchError((error) => {
          console.error('Error fetching tenant lookups:', error);
          return of([]);
        })
      );
  }

  getRoles(tenantId?: string): Observable<Lookup[]> {
    let params = new HttpParams();
    if (tenantId) {
      params = params.set('tenantId', tenantId);
    }

    return this.httpClient
      .get<BaseResponse<LookupRestEntity[]>>(
        prepareRemoteUrl(LookupsRestApiUrl.Roles),
        { params }
      )
      .pipe(
        map(
          (response) =>
            response.result?.map((entity) => this.mapper.map(entity)) || []
        ),
        catchError((error) => {
          console.error('Error fetching role lookups:', error);
          return of([]);
        })
      );
  }

  getPermissions(serviceId?: string): Observable<Lookup[]> {
    let params = new HttpParams();
    if (serviceId) {
      params = params.set('serviceId', serviceId);
    }

    return this.httpClient
      .get<BaseResponse<LookupRestEntity[]>>(
        prepareRemoteUrl(LookupsRestApiUrl.Permissions),
        { params }
      )
      .pipe(
        map(
          (response) =>
            response.result?.map((entity) => this.mapper.map(entity)) || []
        ),
        catchError((error) => {
          console.error('Error fetching permission lookups:', error);
          return of([]);
        })
      );
  }

  getApplications(): Observable<Lookup[]> {
    return this.httpClient
      .get<BaseResponse<LookupRestEntity[]>>(
        prepareRemoteUrl(LookupsRestApiUrl.Applications)
      )
      .pipe(
        map(
          (response) =>
            response.result?.map((entity) => this.mapper.map(entity)) || []
        ),
        catchError((error) => {
          console.error('Error fetching application lookups:', error);
          return of([]);
        })
      );
  }

  getServices(applicationId?: string): Observable<Lookup[]> {
    let params = new HttpParams();
    if (applicationId) {
      params = params.set('applicationId', applicationId);
    }

    return this.httpClient
      .get<BaseResponse<LookupRestEntity[]>>(
        prepareRemoteUrl(LookupsRestApiUrl.Services),
        { params }
      )
      .pipe(
        map(
          (response) =>
            response.result?.map((entity) => this.mapper.map(entity)) || []
        ),
        catchError((error) => {
          console.error('Error fetching service lookups:', error);
          return of([]);
        })
      );
  }

  getSubscriptionPlans(): Observable<Lookup[]> {
    return this.httpClient
      .get<BaseResponse<LookupRestEntity[]>>(
        prepareRemoteUrl(LookupsRestApiUrl.SubscriptionPlans)
      )
      .pipe(
        map(
          (response) =>
            response.result?.map((entity) => this.mapper.map(entity)) || []
        ),
        catchError((error) => {
          console.error('Error fetching subscription plan lookups:', error);
          return of([]);
        })
      );
  }

  getTenantSubscriptions(): Observable<Lookup[]> {
    return this.httpClient
      .get<BaseResponse<LookupRestEntity[]>>(
        prepareRemoteUrl(LookupsRestApiUrl.TenantSubscriptions)
      )
      .pipe(
        map(
          (response) =>
            response.result?.map((entity) => this.mapper.map(entity)) || []
        ),
        catchError((error) => {
          console.error('Error fetching tenant subscription lookups:', error);
          return of([]);
        })
      );
  }

  getGroupedPermissions(
    shouldIncludeManager: boolean
  ): Observable<GroupedPermissionsLookup[]> {
    return this.httpClient
      .get<BaseResponse<GroupedPermissionsLookupRestEntity[]>>(
        prepareRemoteUrl(LookupsRestApiUrl.GroupedPermissions),
        {
          params: new HttpParams().set(
            'shouldIncludeManager',
            String(shouldIncludeManager)
          ),
        }
      )
      .pipe(
        map(
          (response) =>
            response.result?.map((entity) =>
              this.groupedPermissionsMapper.map(entity)
            ) || []
        ),
        catchError((error) => {
          console.error('Error fetching grouped permissions lookups:', error);
          return of([]);
        })
      );
  }

  getGroupedServices(): Observable<GroupedServicesLookup[]> {
    return this.httpClient
      .get<BaseResponse<GroupedServicesLookupRestEntity[]>>(
        prepareRemoteUrl(LookupsRestApiUrl.GroupedServices)
      )
      .pipe(
        map(
          (response) =>
            response.result?.map((entity) =>
              this.groupedServicesMapper.map(entity)
            ) || []
        ),
        catchError((error) => {
          console.error('Error fetching grouped services lookups:', error);
          return of([]);
        })
      );
  }
}
