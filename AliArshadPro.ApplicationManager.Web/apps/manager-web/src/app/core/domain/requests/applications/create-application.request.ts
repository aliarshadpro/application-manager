import { CreateServiceRequest } from './create-service.request';

export class CreateApplicationRequest {
  title: string;
  services: CreateServiceRequest[];

  constructor() {
    this.title = '';
    this.services = [];
  }
}