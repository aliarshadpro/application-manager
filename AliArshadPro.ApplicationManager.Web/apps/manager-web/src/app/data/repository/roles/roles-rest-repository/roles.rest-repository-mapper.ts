import { RoleRestEntity } from './roles-rest.entity';
import { Role } from '../../../../core/domain/models';
import { Mapper } from '../../../../core/base/utils/mapper';
import { PermissionRestRepositoryMapper } from '../../applications/applications-rest-repository/applications.rest-repository-mapper';

export class RolesRestRepositoryMapper implements Mapper<RoleRestEntity, Role> {
  map(param: RoleRestEntity): Role {
    const permissionsMapper = new PermissionRestRepositoryMapper();
    return {
      id: param.id,
      name: param.name,
      permissions: param?.permissions?.map((permission) =>
        permissionsMapper.map(permission)
      ),
      isActive: param.isActive,
      isDeleted: param.isDeleted,
      createdDate: param.createdDate,
      createdBy: param.createdBy,
      modifiedDate: param.modifiedDate,
      modifiedBy: param.modifiedBy,
    };
  }
}
