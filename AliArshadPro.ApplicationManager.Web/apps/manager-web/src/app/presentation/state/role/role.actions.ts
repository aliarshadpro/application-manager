import { BasePagedRequest } from '../../../core/domain/requests/base';
import { Role } from '../../../core/domain/models';
import {
  CreateRoleRequest,
  UpdateRoleRequest,
} from '../../../core/domain/requests/roles';

export class GetRoles {
  static readonly type = '[Role] Get Roles';

  constructor(public payload: BasePagedRequest) {}
}

export class GetRole {
  static readonly type = '[Role] Get Role';

  constructor(public payload: string) {}
}

export class CreateRole {
  static readonly type = '[Role] Create Role';

  constructor(public payload: CreateRoleRequest) {}
}

export class UpdateRole {
  static readonly type = '[Role] Update Role';

  constructor(public payload: UpdateRoleRequest) {}
}

export class DeleteRole {
  static readonly type = '[Role] Delete Role';

  constructor(public payload: string) {}
}

export class SetSelectedRole {
  static readonly type = '[Role] Set Selected Role';

  constructor(public payload: Role | null) {}
}

export class SetOperationSuccess {
  static readonly type = '[Role] Set Operation Success';

  constructor(public payload: boolean | null) {}
}
