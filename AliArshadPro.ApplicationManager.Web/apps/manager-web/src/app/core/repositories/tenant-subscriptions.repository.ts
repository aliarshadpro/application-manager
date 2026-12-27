import { Observable } from 'rxjs';
import { BasePagedRequest } from '../domain/requests/base';
import { BasePage, TenantSubscription } from '../domain/models';
import {
  CreateTenantSubscriptionRequest,
  UpdateTenantSubscriptionRequest,
} from '../domain/requests/tenant-subscriptions';

export abstract class TenantSubscriptionsRepository {
  abstract getTenantSubscriptions(
    request: BasePagedRequest
  ): Observable<BasePage<TenantSubscription>>;

  abstract getTenantSubscription(id: string): Observable<TenantSubscription>;

  abstract createTenantSubscription(
    request: CreateTenantSubscriptionRequest
  ): Observable<TenantSubscription>;

  abstract updateTenantSubscription(
    request: UpdateTenantSubscriptionRequest
  ): Observable<TenantSubscription>;

  abstract deleteTenantSubscription(id: string): Observable<boolean>;
}
