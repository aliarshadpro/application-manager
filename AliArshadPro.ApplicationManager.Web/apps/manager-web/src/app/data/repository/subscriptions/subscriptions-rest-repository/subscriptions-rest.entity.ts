import { ServiceRestEntity } from '../../applications/applications-rest-repository/applications-rest.entity';

export interface SubscriptionRestEntity {
  id: string;
  title: string;
  services: ServiceRestEntity[];
  assignedToUsers?: string[];
  isDeleted: boolean;
  isActive: boolean;
  createdDate: Date;
  createdBy?: string;
  modifiedDate?: Date;
  modifiedBy?: string;
}
