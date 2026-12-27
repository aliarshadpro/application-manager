import { BaseEntity } from './base-entity';
import { Configurations } from './configurations';
import { Role } from './role';
import { User } from './user';

export class Tenant extends BaseEntity {
  organizationName: string;
  url: string;
  configurations: Configurations | undefined;
  users: User[];
  roles: Role[];

  constructor() {
    super();
    this.organizationName = '';
    this.url = '';
    this.configurations = undefined;
    this.users = [];
    this.roles = [];
  }
}
