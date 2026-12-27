import {
  CreateTenantRequest,
  UpdateTenantRequest,
} from '../../../../core/domain/requests/tenants';
import { CreateTenantRestRequest } from './create-tenant-rest.entity';
import { UpdateTenantRestRequest } from './update-tenant-rest.entity';
import { Mapper } from '../../../../core/base/utils/mapper';

export class CreateTenantRestRequestMapper
  implements Mapper<CreateTenantRequest, CreateTenantRestRequest>
{
  map(source: CreateTenantRequest): CreateTenantRestRequest {
    return {
      organizationName: source.organizationName,
      url: source.url,
    };
  }
}

export class UpdateTenantRestRequestMapper implements Mapper<UpdateTenantRequest, UpdateTenantRestRequest> {
  map(source: UpdateTenantRequest): UpdateTenantRestRequest {
    return {
      id: source.id,
      organizationName: source.organizationName,
      url: source.url,
    };
  }
}
