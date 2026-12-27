import {
  ApplicationRestEntity,
  PermissionRestEntity,
  ServiceRestEntity,
} from './applications-rest.entity';
import {
  Application,
  Permission,
  Service,
} from '../../../../core/domain/models';
import { Mapper } from '../../../../core/base/utils/mapper';

export class ApplicationsRestRepositoryMapper
  implements Mapper<ApplicationRestEntity, Application>
{
  map(param: ApplicationRestEntity): Application {
    const serviceMapper = new ServiceRestRepositoryMapper();

    return {
      id: param.id,
      title: param.title,
      services: param.services.map((service) => serviceMapper.map(service)),
      isActive: param.isActive,
      isDeleted: param.isDeleted,
      createdDate: param.createdDate,
      createdBy: param.createdBy,
      modifiedDate: param.modifiedDate,
      modifiedBy: param.modifiedBy,
    };
  }
}

export class PermissionRestRepositoryMapper
  implements Mapper<PermissionRestEntity, Permission>
{
  map(param: PermissionRestEntity): Permission {
    return {
      id: param.id,
      serviceId: param.serviceId,
      name: param.name,
      value: param.value,
      apiEndpoint: param.apiEndpoint,
      httpVerb: param.httpVerb,
      service: new Service(),
      rolePermissions: [],
      userPermissions: [],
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
  private readonly permissionMapper = new PermissionRestRepositoryMapper();

  map(param: ServiceRestEntity): Service {
    return {
      id: param.id,
      applicationId: param.applicationId,
      title: param.title,
      permissions:
        param.permissions?.map((permission) =>
          this.permissionMapper.map(permission)
        ) || [],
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
