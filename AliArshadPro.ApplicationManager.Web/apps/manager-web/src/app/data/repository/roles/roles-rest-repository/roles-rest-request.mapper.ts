import {
  CreateRoleRequest,
  UpdateRoleRequest,
} from '../../../../core/domain/requests/roles';
import { CreateRoleRestRequest } from './create-role-rest.entity';
import { UpdateRoleRestRequest } from './update-role-rest.entity';
import { Mapper } from '../../../../core/base/utils/mapper';

export class CreateRoleRestRequestMapper
  implements Mapper<CreateRoleRequest, CreateRoleRestRequest>
{
  map(source: CreateRoleRequest): CreateRoleRestRequest {
    return {
      name: source.name,
      permissionIds: source.permissionIds,
    };
  }
}

export class UpdateRoleRestRequestMapper implements Mapper<UpdateRoleRequest, UpdateRoleRestRequest> {
  map(source: UpdateRoleRequest): UpdateRoleRestRequest {
    return {
      id: source.id,
      name: source.name,
      permissionIds: source.permissionIds,
    };
  }
}
