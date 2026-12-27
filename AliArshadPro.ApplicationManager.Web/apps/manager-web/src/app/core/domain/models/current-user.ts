import { BaseUser } from './user';

export class CurrentUser extends BaseUser {
  permissions: string[];

  constructor() {
    super();
    this.permissions = [];
  }
}
