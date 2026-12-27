import { CreatePermissionRequest } from './create-permission.request';

export class CreateServiceRequest {
  title: string;
  permissions: CreatePermissionRequest[];

  constructor() {
    this.title = '';
    this.permissions = [];
  }
}