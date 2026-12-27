import { BasePagedRequest } from '../../../core/domain/requests/base';
import { User } from '../../../core/domain/models';
import {
  CreateUserRequest,
  UpdateUserRequest,
} from '../../../core/domain/requests/users';

export class GetUsers {
  static readonly type = '[User] Get Users';

  constructor(public payload: BasePagedRequest) {}
}

export class GetUser {
  static readonly type = '[User] Get User';

  constructor(public payload: string) {}
}

export class CreateUser {
  static readonly type = '[User] Create User';

  constructor(public payload: CreateUserRequest) {}
}

export class UpdateUser {
  static readonly type = '[User] Update User';

  constructor(public payload: UpdateUserRequest) {}
}

export class DeleteUser {
  static readonly type = '[User] Delete User';

  constructor(public payload: string) {}
}

export class SetSelectedUser {
  static readonly type = '[User] Set Selected User';

  constructor(public payload: User | null) {}
}

export class SetOperationSuccess {
  static readonly type = '[User] Set Operation Success';

  constructor(public payload: boolean | null) {}
}
