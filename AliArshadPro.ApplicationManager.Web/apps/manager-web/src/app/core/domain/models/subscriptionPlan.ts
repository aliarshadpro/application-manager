import { BaseEntity } from './base-entity';
import { Service } from './service';

export class SubscriptionPlan extends BaseEntity {
  title: string;
  services: Service[];
  assignedToUsers: string[];

  constructor() {
    super();
    this.title = '';
    this.services = [];
    this.assignedToUsers = [];
  }
}
