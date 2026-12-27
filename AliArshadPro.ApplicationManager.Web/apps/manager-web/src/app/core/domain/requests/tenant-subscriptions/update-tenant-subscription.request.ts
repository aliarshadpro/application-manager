export interface UpdateTenantSubscriptionRequest {
  id: string;
  startsAt?: string | null;
  expiresAt?: string | null;
  maxSeats?: number | null;
}
