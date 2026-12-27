import { PermissionRestEntity } from '../../applications/applications-rest-repository/applications-rest.entity';

export interface RoleRestEntity {
  id: string;
  name: string;
  permissions: PermissionRestEntity[];
  isDeleted: boolean;
  isActive: boolean;
  createdDate: Date;
  createdBy?: string;
  modifiedDate?: Date;
  modifiedBy?: string;
}
