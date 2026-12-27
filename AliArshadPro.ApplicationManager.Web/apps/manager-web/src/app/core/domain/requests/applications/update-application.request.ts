import { CreateServiceRequest } from './create-service.request';

export class UpdateApplicationRequest {
  id: string;
  title: string;
  services: CreateServiceRequest[];

  constructor() {
    this.id = '';
    this.title = '';
    this.services = [];
  }
}