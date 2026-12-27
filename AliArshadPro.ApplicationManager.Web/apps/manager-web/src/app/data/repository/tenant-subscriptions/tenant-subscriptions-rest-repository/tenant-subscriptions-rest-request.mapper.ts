import {
  CreateTenantSubscriptionRequest,
  UpdateTenantSubscriptionRequest,
} from '../../../../core/domain/requests/tenant-subscriptions';
import {
  CreateTenantSubscriptionRestRequest,
  UpdateTenantSubscriptionRestRequest,
} from './tenant-subscriptions-rest.entity';
import { Mapper } from '../../../../core/base/utils/mapper';

export class CreateTenantSubscriptionRestRequestMapper
  implements Mapper<CreateTenantSubscriptionRequest, CreateTenantSubscriptionRestRequest>
{
  map(source: CreateTenantSubscriptionRequest): CreateTenantSubscriptionRestRequest {
    return {
      subscriptionPlanId: source.subscriptionPlanId,
      startsAt: source.startsAt ?? null,
      expiresAt: source.expiresAt ?? null,
      maxSeats: source.maxSeats ?? null,
    };
  }
}

export class UpdateTenantSubscriptionRestRequestMapper
  implements Mapper<UpdateTenantSubscriptionRequest, UpdateTenantSubscriptionRestRequest>
{
  map(source: UpdateTenantSubscriptionRequest): UpdateTenantSubscriptionRestRequest {
    return {
      id: source.id,
      startsAt: source.startsAt ?? null,
      expiresAt: source.expiresAt ?? null,
      maxSeats: source.maxSeats ?? null,
    };
  }
}
