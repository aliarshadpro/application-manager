import { CreateUserRequest } from './create-user.request';

export interface UpdateUserRequest extends CreateUserRequest {
  id: string;
}
