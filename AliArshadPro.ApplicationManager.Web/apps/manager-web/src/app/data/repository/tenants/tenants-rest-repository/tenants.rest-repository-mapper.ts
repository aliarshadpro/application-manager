import { TenantRestEntity } from './tenants-rest.entity';
import { Configurations, Role, Tenant, User } from '../../../../core/domain/models';
import { Mapper } from '../../../../core/base/utils/mapper';

export class TenantsRestRepositoryMapper
  implements Mapper<TenantRestEntity, Tenant>
{
  map(param: TenantRestEntity): Tenant {
    return {
      id: param.id,
      organizationName: param.organizationName,
      url: param.url,
      configurations: (param.configurations ?? undefined) as unknown as Configurations | undefined,
      users: param.users as User[],
      roles: param.roles as Role[],
      isActive: param.isActive,
      isDeleted: param.isDeleted,
      createdDate: param.createdDate,
      createdBy: param.createdBy,
      modifiedDate: param.modifiedDate,
      modifiedBy: param.modifiedBy,
    };
  }
}
