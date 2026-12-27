import { BasePage, Tenant } from '../../../core/domain/models';
import { OperationType } from '../operation-type';

export interface TenantStateModel {
  tenants: BasePage<Tenant> | null;
  selectedTenant: Tenant | null;
  currentTenant: Tenant | null;
  operationSuccess: boolean | null;
  operationType: OperationType | null;
  operationId: number;
  loading: boolean;
  error: string | Error | null;
}

export const defaultTenantState: TenantStateModel = {
  tenants: null,
  selectedTenant: null,
  currentTenant: null,
  operationSuccess: null,
  operationType: null,
  operationId: 0,
  loading: false,
  error: null,
};
