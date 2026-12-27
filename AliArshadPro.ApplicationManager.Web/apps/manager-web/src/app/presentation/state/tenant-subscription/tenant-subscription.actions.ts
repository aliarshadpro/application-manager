import { BasePagedRequest } from '../../../core/domain/requests/base';
import { TenantSubscription } from '../../../core/domain/models';
import {
  CreateTenantSubscriptionRequest,
  UpdateTenantSubscriptionRequest,
} from '../../../core/domain/requests/tenant-subscriptions';

export class GetTenantSubscriptions {
  static readonly type = '[TenantSubscription] Get Tenant Subscriptions';
  constructor(public payload: BasePagedRequest) {}
}

export class GetTenantSubscription {
  static readonly type = '[TenantSubscription] Get Tenant Subscription';
  constructor(public payload: string) {}
}

export class CreateTenantSubscription {
  static readonly type = '[TenantSubscription] Create Tenant Subscription';
  constructor(public payload: CreateTenantSubscriptionRequest) {}
}

export class UpdateTenantSubscription {
  static readonly type = '[TenantSubscription] Update Tenant Subscription';
  constructor(public payload: UpdateTenantSubscriptionRequest) {}
}

export class DeleteTenantSubscription {
  static readonly type = '[TenantSubscription] Delete Tenant Subscription';
  constructor(public payload: string) {}
}

export class SetSelectedTenantSubscription {
  static readonly type = '[TenantSubscription] Set Selected Tenant Subscription';
  constructor(public payload: TenantSubscription | null) {}
}

export class SetOperationSuccess {
  static readonly type = '[TenantSubscription] Set Operation Success';
  constructor(public payload: boolean | null) {}
}

