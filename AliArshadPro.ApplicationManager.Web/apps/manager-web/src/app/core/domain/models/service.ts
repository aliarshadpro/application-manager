import { BaseEntity } from './base-entity';
import { Application } from './application';
import { Permission } from './permission';

export class Service extends BaseEntity {
  applicationId: string;
  application: Application | undefined;
  title: string;
  permissions: Permission[];
  subscriptionPlans: string[];

  constructor() {
    super();
    this.applicationId = '';
    this.application = undefined;
    this.title = '';
    this.permissions = [];
    this.subscriptionPlans = [];
  }
}
