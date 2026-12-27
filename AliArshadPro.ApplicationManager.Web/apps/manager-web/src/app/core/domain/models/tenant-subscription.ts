import { BaseEntity } from './base-entity';
import { SubscriptionPlan } from './subscriptionPlan';

export class TenantSubscription extends BaseEntity {
  tenantId: string;
  subscriptionPlanId: string;
  subscriptionPlan: SubscriptionPlan | null;
  startsAt: string;
  expiresAt: string | null;
  maxSeats: number | null;
  assignedSeats: number;
  remainingSeats: number | null;

  constructor() {
    super();
    this.tenantId = '';
    this.subscriptionPlanId = '';
    this.subscriptionPlan = null;
    this.startsAt = '';
    this.expiresAt = null;
    this.maxSeats = null;
    this.assignedSeats = 0;
    this.remainingSeats = null;
  }
}
