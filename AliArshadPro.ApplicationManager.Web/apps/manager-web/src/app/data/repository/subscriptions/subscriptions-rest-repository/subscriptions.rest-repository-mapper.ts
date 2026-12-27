import { SubscriptionRestEntity } from './subscriptions-rest.entity';
import { Service, SubscriptionPlan } from '../../../../core/domain/models';
import { Mapper } from '../../../../core/base/utils/mapper';
import { PermissionRestRepositoryMapper } from '../../applications/applications-rest-repository/applications.rest-repository-mapper';
import { ServiceRestEntity } from '../../applications/applications-rest-repository/applications-rest.entity';

export class SubscriptionsRestRepositoryMapper
  implements Mapper<SubscriptionRestEntity, SubscriptionPlan>
{
  map(param: SubscriptionRestEntity): SubscriptionPlan {
    const serviceMapper = new ServiceRestRepositoryMapper();

    return {
      id: param.id,
      title: param.title,
      services: param.services.map((service) => serviceMapper.map(service)),
      assignedToUsers: param.assignedToUsers ?? [],
      isActive: param.isActive,
      isDeleted: param.isDeleted,
      createdDate: param.createdDate,
      createdBy: param.createdBy,
      modifiedDate: param.modifiedDate,
      modifiedBy: param.modifiedBy,
    };
  }
}

export class ServiceRestRepositoryMapper
  implements Mapper<ServiceRestEntity, Service>
{
  map(param: ServiceRestEntity): Service {
    const permissionMapper = new PermissionRestRepositoryMapper();

    return {
      id: param.id,
      applicationId: param.applicationId,
      title: param.title,
      permissions: param.permissions?.map((permission) =>
        permissionMapper.map(permission)
      ),
      subscriptionPlans: param.subscriptionPlans,
      application: undefined,
      isActive: param.isActive,
      isDeleted: param.isDeleted,
      createdDate: param.createdDate,
      createdBy: param.createdBy,
      modifiedDate: param.modifiedDate,
      modifiedBy: param.modifiedBy,
    };
  }
}
