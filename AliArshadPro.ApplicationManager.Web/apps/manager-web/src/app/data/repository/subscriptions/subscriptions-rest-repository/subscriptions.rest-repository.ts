import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { SubscriptionsRepository } from '../../../../core/repositories/subscriptions.repository';
import { BasePagedRequest } from '../../../../core/domain/requests/base';
import { BasePage, SubscriptionPlan } from '../../../../core/domain/models';
import {
  CreateSubscriptionRequest,
  UpdateSubscriptionRequest,
} from '../../../../core/domain/requests/subscriptions';
import { BasePagedResponse, BaseResponse } from '../../../utils/base-entities';
import {
  prepareDefaultQueryParams,
  prepareRemoteUrl,
} from '../../../utils/helper.functions';
import { SubscriptionsRestApiUrl } from './subscriptions-rest.apiUrl';
import { catchError, map } from 'rxjs/operators';
import { SubscriptionRestEntity } from './subscriptions-rest.entity';
import { SubscriptionsRestRepositoryMapper } from './subscriptions.rest-repository-mapper';
import {
  CreateSubscriptionRestRequestMapper,
  UpdateSubscriptionRestRequestMapper,
} from './subscriptions-rest-request.mapper';

@Injectable()
export class SubscriptionsRestRepository implements SubscriptionsRepository {
  getSubscriptions(
    request: BasePagedRequest
  ): Observable<BasePage<SubscriptionPlan>> {
    const mapper = new SubscriptionsRestRepositoryMapper();

    return this.httpClient
      .get<BaseResponse<BasePagedResponse<SubscriptionRestEntity>>>(
        prepareRemoteUrl(SubscriptionsRestApiUrl.Subscriptions),
        {
          params: prepareDefaultQueryParams(request),
        }
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error fetching subscriptions:', error);
          return of(error);
        }),
        map((page) => {
          const subscriptions = page.data.map(
            (entity: SubscriptionRestEntity) => mapper.map(entity)
          );
          return {
            data: subscriptions,
            totalRecords: page.totalRecords,
          } as BasePage<SubscriptionPlan>;
        })
      );
  }

  getSubscription(id: string): Observable<SubscriptionPlan> {
    const mapper = new SubscriptionsRestRepositoryMapper();

    return this.httpClient
      .get<BaseResponse<SubscriptionRestEntity>>(
        `${prepareRemoteUrl(SubscriptionsRestApiUrl.Subscriptions)}/${id}`
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error fetching subscription:', error);
          return of(error);
        })
      )
      .pipe(map(mapper.map));
  }

  createSubscription(
    subscription: CreateSubscriptionRequest
  ): Observable<boolean> {
    const requestMapper = new CreateSubscriptionRestRequestMapper();
    const createSubscriptionRestRequest = requestMapper.map(subscription);

    return this.httpClient
      .post<BaseResponse<SubscriptionRestEntity>>(
        prepareRemoteUrl(SubscriptionsRestApiUrl.Subscriptions),
        createSubscriptionRestRequest
      )
      .pipe(
        map((response) => response.successful),
        catchError((error) => {
          console.error('Error creating subscription:', error);
          return of(error);
        })
      );
  }

  updateSubscription(
    subscription: UpdateSubscriptionRequest
  ): Observable<SubscriptionPlan> {
    const requestMapper = new UpdateSubscriptionRestRequestMapper();
    const responseMapper = new SubscriptionsRestRepositoryMapper();
    const updateSubscriptionRestRequest = requestMapper.map(subscription);

    return this.httpClient
      .put<BaseResponse<SubscriptionRestEntity>>(
        `${prepareRemoteUrl(SubscriptionsRestApiUrl.Subscriptions)}/${
          subscription.id
        }`,
        updateSubscriptionRestRequest
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error updating subscription:', error);
          return of(error);
        })
      )
      .pipe(map(responseMapper.map));
  }

  deleteSubscription(id: string): Observable<boolean> {
    return this.httpClient
      .delete<BaseResponse<boolean>>(
        `${prepareRemoteUrl(SubscriptionsRestApiUrl.Subscriptions)}/${id}`
      )
      .pipe(
        map((response) => response.successful),
        catchError((error) => {
          console.error('Error deleting subscription:', error);
          return of(error);
        })
      );
  }

  private readonly httpClient: HttpClient = inject(HttpClient);
}
