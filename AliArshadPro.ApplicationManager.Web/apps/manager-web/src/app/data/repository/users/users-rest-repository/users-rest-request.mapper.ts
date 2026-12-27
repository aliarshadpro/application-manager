import {
  CreateUserRequest,
  UpdateUserRequest,
} from '../../../../core/domain/requests/users';
import { CreateUserRestRequest } from './create-user-rest.entity';
import { UpdateUserRestRequest } from './update-user-rest.entity';
import { Mapper } from '../../../../core/base/utils/mapper';

export class CreateUserRestRequestMapper
  implements Mapper<CreateUserRequest, CreateUserRestRequest>
{
  map(source: CreateUserRequest): CreateUserRestRequest {
    return {
      firstName: source.firstName,
      lastName: source.lastName,
      displayName: source.displayName,
      userName: source.userName,
      password: source.password,
      email: source.email,
      phoneNumber: source.phoneNumber,
      tenantSubscriptionId: source.tenantSubscriptionId ?? null,
      rolesId: source.rolesId,
      permissionIds: source.permissionIds,
    };
  }
}

export class UpdateUserRestRequestMapper
  implements Mapper<UpdateUserRequest, UpdateUserRestRequest>
{
  map(source: UpdateUserRequest): UpdateUserRestRequest {
    return {
      id: source.id,
      firstName: source.firstName,
      lastName: source.lastName,
      displayName: source.displayName,
      userName: source.userName,
      email: source.email,
      phoneNumber: source.phoneNumber,
      tenantSubscriptionId: source.tenantSubscriptionId ?? null,
      rolesId: source.rolesId,
      permissionIds: source.permissionIds,
    };
  }
}
