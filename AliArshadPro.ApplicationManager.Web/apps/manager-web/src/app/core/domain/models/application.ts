import { BaseEntity } from './base-entity';
import { Service } from './service';

export class Application extends BaseEntity {
  title: string;
  services: Service[];

  constructor() {
    super();
    this.title = '';
    this.services = [];
  }
}
