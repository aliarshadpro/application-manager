import { Application, BasePage } from '../../../core/domain/models';
import { OperationType } from '../operation-type';

export interface ApplicationStateModel {
  applications: BasePage<Application> | null;
  selectedApplication: Application | null;
  operationSuccess: boolean | null;
  operationType: OperationType | null;
  operationId: number;
  loading: boolean;
  error: string | Error | null;
}

export const defaultApplicationState: ApplicationStateModel = {
  applications: null,
  selectedApplication: null,
  operationSuccess: null,
  operationType: null,
  operationId: 0,
  loading: false,
  error: null,
};
