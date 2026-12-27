import { BasePage, Role } from '../../../core/domain/models';
import { OperationType } from '../operation-type';

export interface RoleStateModel {
  roles: BasePage<Role> | null;
  selectedRole: Role | null;
  operationSuccess: boolean | null;
  operationType: OperationType | null;
  operationId: number;
  loading: boolean;
  error: string | Error | null;
}

export const defaultRoleState: RoleStateModel = {
  roles: null,
  selectedRole: null,
  operationSuccess: null,
  operationType: null,
  operationId: 0,
  loading: false,
  error: null,
};
