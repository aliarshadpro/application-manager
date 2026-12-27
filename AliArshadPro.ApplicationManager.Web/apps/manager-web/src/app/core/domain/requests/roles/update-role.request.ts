import { CreateRoleRequest } from './create-role.request';

export interface UpdateRoleRequest extends CreateRoleRequest {
  id: string;
}