import { BasePage, TenantSubscription } from '../../../core/domain/models';
import { OperationType } from '../operation-type';

export interface TenantSubscriptionStateModel {
  tenantSubscriptions: BasePage<TenantSubscription> | null;
  selectedTenantSubscription: TenantSubscription | null;
  operationSuccess: boolean | null;
  operationType: OperationType | null;
  operationId: number;
  loading: boolean;
  error: string | Error | null;
}

export const defaultTenantSubscriptionState: TenantSubscriptionStateModel = {
  tenantSubscriptions: null,
  selectedTenantSubscription: null,
  operationSuccess: null,
  operationType: null,
  operationId: 0,
  loading: false,
  error: null,
};
