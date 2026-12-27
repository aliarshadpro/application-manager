export class BaseEntity {
  id: string;
  isDeleted: boolean;
  isActive: boolean;
  createdDate: Date;
  createdBy?: string;
  modifiedDate?: Date;
  modifiedBy?: string;

  constructor() {
    this.id = '';
    this.isDeleted = false;
    this.isActive = true;
    this.createdDate = new Date();
  }
}
