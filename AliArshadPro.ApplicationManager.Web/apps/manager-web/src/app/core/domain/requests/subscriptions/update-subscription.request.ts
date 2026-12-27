export class UpdateSubscriptionRequest {
  id: string;
  title: string;
  serviceIds: string[];

  constructor() {
    this.id = '';
    this.title = '';
    this.serviceIds = [];
  }
}