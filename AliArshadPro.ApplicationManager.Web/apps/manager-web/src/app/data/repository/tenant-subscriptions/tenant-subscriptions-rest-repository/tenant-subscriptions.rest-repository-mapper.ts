import { Mapper } from '../../../../core/base/utils/mapper';
import { TenantSubscription } from '../../../../core/domain/models';
import { SubscriptionsRestRepositoryMapper } from '../../subscriptions/subscriptions-rest-repository/subscriptions.rest-repository-mapper';
import { TenantSubscriptionRestEntity } from './tenant-subscriptions-rest.entity';

export class TenantSubscriptionsRestRepositoryMapper
  implements Mapper<TenantSubscriptionRestEntity, TenantSubscription>
{
  map(param: TenantSubscriptionRestEntity): TenantSubscription {
    const subscriptionPlanMapper = new SubscriptionsRestRepositoryMapper();

    return {
      id: param.id,
      tenantId: param.tenantId,
      subscriptionPlanId: param.subscriptionPlanId,
      subscriptionPlan: param.subscriptionPlan
        ? subscriptionPlanMapper.map(param.subscriptionPlan)
        : null,
      startsAt: param.startsAt,
      expiresAt: param.expiresAt,
      maxSeats: param.maxSeats,
      assignedSeats: param.assignedSeats,
      remainingSeats: param.remainingSeats,
      isActive: param.isActive,
      isDeleted: param.isDeleted,
      createdDate: new Date(param.createdDate),
      createdBy: param.createdBy,
      modifiedDate: param.modifiedDate ? new Date(param.modifiedDate) : undefined,
      modifiedBy: param.modifiedBy,
    };
  }
}
