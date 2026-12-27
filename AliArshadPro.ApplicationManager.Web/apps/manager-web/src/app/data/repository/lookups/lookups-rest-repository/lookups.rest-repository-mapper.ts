import {
  GroupedPermissionsLookupRestEntity,
  GroupedServicesLookupRestEntity,
  LookupRestEntity,
  LookupWithCodeRestEntity,
  PermissionLookupRestEntity,
  ServiceLookupRestEntity,
  ServicePermissionsRestEntity,
} from './lookups-rest.entity';
import {
  GroupedPermissionsLookup,
  Lookup,
  LookupWithCode,
  PermissionLookup,
  ServicePermissionsLookup,
} from '../../../../core/domain/models';
import {
  GroupedServicesLookup,
  ServiceLookup,
} from '../../../../core/domain/models/grouped-services-lookup';
import { Mapper } from '../../../../core/base/utils/mapper';

export class LookupsRestRepositoryMapper
  implements Mapper<LookupRestEntity, Lookup>
{
  map(entity: LookupRestEntity): Lookup {
    const lookup = new Lookup();
    lookup.id = entity.id;
    lookup.name = entity.name;
    lookup.description = entity.description;
    lookup.isActive = entity.isActive;
    return lookup;
  }
}

export class LookupsWithCodeRestRepositoryMapper
  implements Mapper<LookupWithCodeRestEntity, LookupWithCode>
{
  map(entity: LookupWithCodeRestEntity): LookupWithCode {
    const lookupWithCode = new LookupWithCode();
    lookupWithCode.id = entity.id;
    lookupWithCode.name = entity.name;
    lookupWithCode.description = entity.description;
    lookupWithCode.isActive = entity.isActive;
    lookupWithCode.code = entity.code;
    return lookupWithCode;
  }
}

export class PermissionLookupRestRepositoryMapper
  implements Mapper<PermissionLookupRestEntity, PermissionLookup>
{
  map(entity: PermissionLookupRestEntity): PermissionLookup {
    return {
      id: entity.id,
      name: entity.name,
      value: entity.value,
      apiEndpoint: entity.apiEndpoint,
      httpVerb: entity.httpVerb,
      isActive: entity.isActive,
    };
  }
}

export class ServicePermissionsRestRepositoryMapper
  implements Mapper<ServicePermissionsRestEntity, ServicePermissionsLookup>
{
  private readonly permissionMapper =
    new PermissionLookupRestRepositoryMapper();

  map(entity: ServicePermissionsRestEntity): ServicePermissionsLookup {
    return {
      serviceId: entity.serviceId,
      serviceName: entity.serviceName,
      permissions: entity.permissions.map((permission) =>
        this.permissionMapper.map(permission)
      ),
    };
  }
}

export class GroupedPermissionsLookupRestRepositoryMapper
  implements
    Mapper<GroupedPermissionsLookupRestEntity, GroupedPermissionsLookup>
{
  private readonly serviceMapper = new ServicePermissionsRestRepositoryMapper();

  map(entity: GroupedPermissionsLookupRestEntity): GroupedPermissionsLookup {
    return {
      applicationId: entity.applicationId,
      applicationName: entity.applicationName,
      services: entity.services.map((service) =>
        this.serviceMapper.map(service)
      ),
    };
  }
}

export class ServiceLookupRestRepositoryMapper
  implements Mapper<ServiceLookupRestEntity, ServiceLookup>
{
  map(entity: ServiceLookupRestEntity): ServiceLookup {
    return {
      id: entity.id,
      name: entity.name,
      isActive: entity.isActive,
      createdDate: new Date(entity.createdDate),
      createdBy: entity.createdBy,
      permissionsCount: entity.permissionsCount,
      subscriptionPlansCount: entity.subscriptionPlansCount,
    };
  }
}

export class GroupedServicesLookupRestRepositoryMapper
  implements
    Mapper<GroupedServicesLookupRestEntity, GroupedServicesLookup>
{
  private readonly serviceMapper = new ServiceLookupRestRepositoryMapper();

  map(entity: GroupedServicesLookupRestEntity): GroupedServicesLookup {
    return {
      applicationId: entity.applicationId,
      applicationName: entity.applicationName,
      applicationIsActive: entity.applicationIsActive,
      applicationCreatedDate: new Date(entity.applicationCreatedDate),
      services: entity.services.map((service) =>
        this.serviceMapper.map(service)
      ),
    };
  }
}
