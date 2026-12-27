import { BasePagedRequest } from '../domain/requests/base';
import { BasePage, SubscriptionPlan } from '../domain/models';
import { Observable } from 'rxjs';
import {
  CreateSubscriptionRequest,
  UpdateSubscriptionRequest,
} from '../domain/requests/subscriptions';

export abstract class SubscriptionsRepository {
  abstract getSubscriptions(
    request: BasePagedRequest
  ): Observable<BasePage<SubscriptionPlan>>;

  abstract getSubscription(id: string): Observable<SubscriptionPlan>;

  abstract createSubscription(
    subscription: CreateSubscriptionRequest
  ): Observable<boolean>;

  abstract updateSubscription(
    subscription: UpdateSubscriptionRequest
  ): Observable<SubscriptionPlan>;

  abstract deleteSubscription(id: string): Observable<boolean>;
}
