import {
  CreateSubscriptionRequest,
  UpdateSubscriptionRequest,
} from '../../../../core/domain/requests/subscriptions';
import { CreateSubscriptionRestRequest } from './create-subscription-rest.entity';
import { UpdateSubscriptionRestRequest } from './update-subscription-rest.entity';
import { Mapper } from '../../../../core/base/utils/mapper';

export class CreateSubscriptionRestRequestMapper
  implements Mapper<CreateSubscriptionRequest, CreateSubscriptionRestRequest>
{
  map(source: CreateSubscriptionRequest): CreateSubscriptionRestRequest {
    return {
      title: source.title,
      serviceIds: source.serviceIds,
    };
  }
}

export class UpdateSubscriptionRestRequestMapper implements Mapper<UpdateSubscriptionRequest, UpdateSubscriptionRestRequest> {
  map(source: UpdateSubscriptionRequest): UpdateSubscriptionRestRequest {
    return {
      id: source.id,
      title: source.title,
      serviceIds: source.serviceIds,
    };
  }
}
