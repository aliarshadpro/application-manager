import { BasePagedRequest } from '../../../core/domain/requests/base';
import { SubscriptionPlan } from '../../../core/domain/models';
import {
  CreateSubscriptionRequest,
  UpdateSubscriptionRequest,
} from '../../../core/domain/requests/subscriptions';

export class GetSubscriptions {
  static readonly type = '[Subscription] Get Subscriptions';

  constructor(public payload: BasePagedRequest) {}
}

export class GetSubscription {
  static readonly type = '[Subscription] Get Subscription';

  constructor(public payload: string) {}
}

export class CreateSubscription {
  static readonly type = '[Subscription] Create Subscription';

  constructor(public payload: CreateSubscriptionRequest) {}
}

export class UpdateSubscription {
  static readonly type = '[Subscription] Update Subscription';

  constructor(public payload: UpdateSubscriptionRequest) {}
}

export class DeleteSubscription {
  static readonly type = '[Subscription] Delete Subscription';

  constructor(public payload: string) {}
}

export class SetSelectedSubscription {
  static readonly type = '[Subscription] Set Selected Subscription';

  constructor(public payload: SubscriptionPlan | null) {}
}

export class SetOperationSuccess {
  static readonly type = '[Subscription] Set Operation Success';

  constructor(public payload: boolean | null) {}
}
