export class CreateSubscriptionRequest {
  title: string;
  serviceIds: string[];

  constructor() {
    this.title = '';
    this.serviceIds = [];
  }
}