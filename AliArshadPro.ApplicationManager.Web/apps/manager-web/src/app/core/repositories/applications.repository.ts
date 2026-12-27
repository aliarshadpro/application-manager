import { BasePagedRequest } from '../domain/requests/base';
import { Application, BasePage } from '../domain/models';
import { Observable } from 'rxjs';
import {
  CreateApplicationRequest,
  UpdateApplicationRequest,
} from '../domain/requests/applications';

export abstract class ApplicationsRepository {
  abstract getApplications(
    request: BasePagedRequest
  ): Observable<BasePage<Application>>;

  abstract getApplication(id: string): Observable<Application>;

  abstract createApplication(
    application: CreateApplicationRequest
  ): Observable<boolean>;

  abstract updateApplication(
    application: UpdateApplicationRequest
  ): Observable<Application>;

  abstract deleteApplication(id: string): Observable<boolean>;
}
