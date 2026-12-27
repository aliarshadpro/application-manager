import { SubscriptionRestEntity } from '../../subscriptions/subscriptions-rest-repository/subscriptions-rest.entity';

export interface TenantSubscriptionRestEntity {
  id: string;
  tenantId: string;
  subscriptionPlanId: string;
  subscriptionPlan: SubscriptionRestEntity | null;
  startsAt: string;
  expiresAt: string | null;
  maxSeats: number | null;
  assignedSeats: number;
  remainingSeats: number | null;
  isDeleted: boolean;
  isActive: boolean;
  createdDate: string;
  createdBy?: string;
  modifiedDate?: string;
  modifiedBy?: string;
}

export interface CreateTenantSubscriptionRestRequest {
  subscriptionPlanId: string;
  startsAt?: string | null;
  expiresAt?: string | null;
  maxSeats?: number | null;
}

export interface UpdateTenantSubscriptionRestRequest {
  id: string;
  startsAt?: string | null;
  expiresAt?: string | null;
  maxSeats?: number | null;
}
