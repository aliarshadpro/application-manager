export interface CreateTenantSubscriptionRequest {
  subscriptionPlanId: string;
  startsAt?: string | null;
  expiresAt?: string | null;
  maxSeats?: number | null;
}
