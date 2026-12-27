import { BasePage, User } from '../../../core/domain/models';
import { OperationType } from '../operation-type';

export interface UserStateModel {
  users: BasePage<User> | null;
  selectedUser: User | null;
  operationSuccess: boolean | null;
  operationType: OperationType | null;
  operationId: number;
  loading: boolean;
  error: string | Error | null;
}

export const defaultUserState: UserStateModel = {
  users: null,
  selectedUser: null,
  operationSuccess: null,
  operationType: null,
  operationId: 0,
  loading: false,
  error: null,
};
