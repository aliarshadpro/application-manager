import { BaseEntity } from './base-entity';
import { Permission } from './permission';

export class Role extends BaseEntity {
  name: string;
  permissions: Permission[];

  constructor() {
    super();
    this.name = '';
    this.permissions = [];
  }
}
