import { BasePagedRequest } from '../../../core/domain/requests/base';
import { Application } from '../../../core/domain/models';
import {
  CreateApplicationRequest,
  UpdateApplicationRequest,
} from '../../../core/domain/requests/applications';

export class GetApplications {
  static readonly type = '[Application] Get Applications';

  constructor(public payload: BasePagedRequest) {}
}

export class GetApplication {
  static readonly type = '[Application] Get Application';

  constructor(public payload: string) {}
}

export class CreateApplication {
  static readonly type = '[Application] Create Application';

  constructor(public payload: CreateApplicationRequest) {}
}

export class UpdateApplication {
  static readonly type = '[Application] Update Application';

  constructor(public payload: UpdateApplicationRequest) {}
}

export class DeleteApplication {
  static readonly type = '[Application] Delete Application';

  constructor(public payload: string) {}
}

export class SetSelectedApplication {
  static readonly type = '[Application] Set Selected Application';

  constructor(public payload: Application | null) {}
}

export class SetOperationSuccess {
  static readonly type = '[Application] Set Operation Success';

  constructor(public payload: boolean | null) {}
}
