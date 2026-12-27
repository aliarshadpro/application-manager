import { BasePage, SubscriptionPlan } from '../../../core/domain/models';
import { OperationType } from '../operation-type';

export interface SubscriptionStateModel {
  subscriptions: BasePage<SubscriptionPlan> | null;
  selectedSubscription: SubscriptionPlan | null;
  operationSuccess: boolean | null;
  operationType: OperationType | null;
  operationId: number;
  loading: boolean;
  error: string | Error | null;
}

export const defaultSubscriptionState: SubscriptionStateModel = {
  subscriptions: null,
  selectedSubscription: null,
  operationSuccess: null,
  operationType: null,
  operationId: 0,
  loading: false,
  error: null,
};
