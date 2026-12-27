import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { BasePagedRequest } from '../../../../core/domain/requests/base';
import { BasePage, TenantSubscription } from '../../../../core/domain/models';
import { TenantSubscriptionsRepository } from '../../../../core/repositories';
import {
  CreateTenantSubscriptionRequest,
  UpdateTenantSubscriptionRequest,
} from '../../../../core/domain/requests/tenant-subscriptions';
import { BasePagedResponse, BaseResponse } from '../../../utils/base-entities';
import {
  prepareDefaultQueryParams,
  prepareRemoteUrl,
} from '../../../utils/helper.functions';
import { TenantSubscriptionsRestApiUrl } from './tenant-subscriptions-rest.apiUrl';
import { TenantSubscriptionRestEntity } from './tenant-subscriptions-rest.entity';
import { TenantSubscriptionsRestRepositoryMapper } from './tenant-subscriptions.rest-repository-mapper';
import {
  CreateTenantSubscriptionRestRequestMapper,
  UpdateTenantSubscriptionRestRequestMapper,
} from './tenant-subscriptions-rest-request.mapper';

@Injectable()
export class TenantSubscriptionsRestRepository
  implements TenantSubscriptionsRepository
{
  private readonly httpClient: HttpClient = inject(HttpClient);

  getTenantSubscriptions(
    request: BasePagedRequest
  ): Observable<BasePage<TenantSubscription>> {
    const mapper = new TenantSubscriptionsRestRepositoryMapper();

    return this.httpClient
      .get<BaseResponse<BasePagedResponse<TenantSubscriptionRestEntity>>>(
        prepareRemoteUrl(TenantSubscriptionsRestApiUrl.TenantSubscriptions),
        {
          params: prepareDefaultQueryParams(request),
        }
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error fetching tenant subscriptions:', error);
          return of(error);
        }),
        map((page) => {
          const data = page.data.map((entity: TenantSubscriptionRestEntity) =>
            mapper.map(entity)
          );
          return {
            data,
            totalRecords: page.totalRecords,
          } as BasePage<TenantSubscription>;
        })
      );
  }

  getTenantSubscription(id: string): Observable<TenantSubscription> {
    const mapper = new TenantSubscriptionsRestRepositoryMapper();

    return this.httpClient
      .get<BaseResponse<TenantSubscriptionRestEntity>>(
        `${prepareRemoteUrl(TenantSubscriptionsRestApiUrl.TenantSubscriptions)}/${id}`
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error fetching tenant subscription:', error);
          return of(error);
        })
      )
      .pipe(map(mapper.map));
  }

  createTenantSubscription(
    request: CreateTenantSubscriptionRequest
  ): Observable<TenantSubscription> {
    const requestMapper = new CreateTenantSubscriptionRestRequestMapper();
    const responseMapper = new TenantSubscriptionsRestRepositoryMapper();

    return this.httpClient
      .post<BaseResponse<TenantSubscriptionRestEntity>>(
        prepareRemoteUrl(TenantSubscriptionsRestApiUrl.TenantSubscriptions),
        requestMapper.map(request)
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error creating tenant subscription:', error);
          return of(error);
        })
      )
      .pipe(map(responseMapper.map));
  }

  updateTenantSubscription(
    request: UpdateTenantSubscriptionRequest
  ): Observable<TenantSubscription> {
    const requestMapper = new UpdateTenantSubscriptionRestRequestMapper();
    const responseMapper = new TenantSubscriptionsRestRepositoryMapper();

    return this.httpClient
      .put<BaseResponse<TenantSubscriptionRestEntity>>(
        `${prepareRemoteUrl(TenantSubscriptionsRestApiUrl.TenantSubscriptions)}/${request.id}`,
        requestMapper.map(request)
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error updating tenant subscription:', error);
          return of(error);
        })
      )
      .pipe(map(responseMapper.map));
  }

  deleteTenantSubscription(id: string): Observable<boolean> {
    return this.httpClient
      .delete<BaseResponse<boolean>>(
        `${prepareRemoteUrl(TenantSubscriptionsRestApiUrl.TenantSubscriptions)}/${id}`
      )
      .pipe(
        map((response) => response.successful),
        catchError((error) => {
          console.error('Error deleting tenant subscription:', error);
          return of(error);
        })
      );
  }
}
