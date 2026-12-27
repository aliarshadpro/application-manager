import { BaseEntity } from './base-entity';
import { Role } from './role';
import { User } from './user';

import { Service } from './service';

export class Permission extends BaseEntity {
  name: string;
  serviceId: string;
  service: Service;
  value: string;
  apiEndpoint: string;
  httpVerb: number;
  rolePermissions?: Role[];
  userPermissions?: User[];

  constructor() {
    super();
    this.name = '';
    this.serviceId = '';
    this.service = new Service();
    this.value = '';
    this.apiEndpoint = '';
    this.httpVerb = 0; // Assuming 0 is a default value for HTTP verb
    this.rolePermissions = undefined;
    this.userPermissions = undefined;
  }
}
