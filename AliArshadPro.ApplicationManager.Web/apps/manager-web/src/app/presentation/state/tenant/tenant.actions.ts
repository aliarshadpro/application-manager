import { BasePagedRequest } from '../../../core/domain/requests/base';
import { Tenant } from '../../../core/domain/models';
import {
  CreateTenantRequest,
  UpdateTenantRequest,
} from '../../../core/domain/requests/tenants';

export class GetTenants {
  static readonly type = '[Tenant] Get Tenants';

  constructor(public payload: BasePagedRequest) {}
}

export class GetTenant {
  static readonly type = '[Tenant] Get Tenant';

  constructor(public payload: string) {}
}

export class CreateTenant {
  static readonly type = '[Tenant] Create Tenant';

  constructor(public payload: CreateTenantRequest) {}
}

export class UpdateTenant {
  static readonly type = '[Tenant] Update Tenant';

  constructor(public payload: UpdateTenantRequest) {}
}

export class DeleteTenant {
  static readonly type = '[Tenant] Delete Tenant';

  constructor(public payload: string) {}
}

export class SetSelectedTenant {
  static readonly type = '[Tenant] Set Selected Tenant';

  constructor(public payload: Tenant | null) {}
}

export class SetCurrentTenant {
  static readonly type = '[Tenant] Set Current Tenant';

  constructor(public payload: Tenant | null) {}
}

export class SetOperationSuccess {
  static readonly type = '[Tenant] Set Operation Success';

  constructor(public payload: boolean | null) {}
}
