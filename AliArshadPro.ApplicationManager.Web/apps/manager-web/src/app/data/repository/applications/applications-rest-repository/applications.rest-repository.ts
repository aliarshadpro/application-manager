import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { ApplicationsRepository } from '../../../../core/repositories/applications.repository';
import { BasePagedRequest } from '../../../../core/domain/requests/base';
import { Application, BasePage } from '../../../../core/domain/models';
import {
  CreateApplicationRequest,
  UpdateApplicationRequest,
} from '../../../../core/domain/requests/applications';
import { BasePagedResponse, BaseResponse } from '../../../utils/base-entities';
import {
  prepareDefaultQueryParams,
  prepareRemoteUrl,
} from '../../../utils/helper.functions';
import { ApplicationsRestApiUrl } from './applications-rest.apiUrl';
import { catchError, map } from 'rxjs/operators';
import { ApplicationRestEntity } from './applications-rest.entity';
import { ApplicationsRestRepositoryMapper } from './applications.rest-repository-mapper';
import {
  CreateApplicationRestRequestMapper,
  UpdateApplicationRestRequestMapper,
} from './applications-rest-request.mapper';

@Injectable()
export class ApplicationsRestRepository implements ApplicationsRepository {
  private readonly httpClient: HttpClient = inject(HttpClient);

  getApplications(
    request: BasePagedRequest
  ): Observable<BasePage<Application>> {
    const mapper = new ApplicationsRestRepositoryMapper();

    return this.httpClient
      .get<BaseResponse<BasePagedResponse<ApplicationRestEntity>>>(
        prepareRemoteUrl(ApplicationsRestApiUrl.Applications),
        {
          params: prepareDefaultQueryParams(request),
        }
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error fetching applications:', error);
          return of(error);
        }),
        map((page) => {
          const applications = page.data.map((entity: ApplicationRestEntity) =>
            mapper.map(entity)
          );
          return {
            data: applications,
            totalRecords: page.totalRecords,
          } as BasePage<Application>;
        })
      );
  }

  getApplication(id: string): Observable<Application> {
    const mapper = new ApplicationsRestRepositoryMapper();

    return this.httpClient
      .get<BaseResponse<ApplicationRestEntity>>(
        `${prepareRemoteUrl(ApplicationsRestApiUrl.Applications)}/${id}`
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error fetching application:', error);
          return of(error);
        })
      )
      .pipe(map(mapper.map));
  }

  createApplication(
    application: CreateApplicationRequest
  ): Observable<boolean> {
    const requestMapper = new CreateApplicationRestRequestMapper();
    const restRequest = requestMapper.map(application);

    return this.httpClient
      .post<BaseResponse<ApplicationRestEntity>>(
        prepareRemoteUrl(ApplicationsRestApiUrl.Applications),
        restRequest
      )
      .pipe(
        map((response) => response.successful),
        catchError((error) => {
          console.error('Error creating application:', error);
          return of(error);
        })
      );
  }

  updateApplication(
    application: UpdateApplicationRequest
  ): Observable<Application> {
    const requestMapper = new UpdateApplicationRestRequestMapper();
    const responseMapper = new ApplicationsRestRepositoryMapper();
    const restRequest = requestMapper.map(application);

    return this.httpClient
      .put<BaseResponse<ApplicationRestEntity>>(
        `${prepareRemoteUrl(ApplicationsRestApiUrl.Applications)}/${
          application.id
        }`,
        restRequest
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error updating application:', error);
          return of(error);
        })
      )
      .pipe(map(responseMapper.map));
  }

  deleteApplication(id: string): Observable<boolean> {
    return this.httpClient
      .delete<BaseResponse<boolean>>(
        `${prepareRemoteUrl(ApplicationsRestApiUrl.Applications)}/${id}`
      )
      .pipe(
        map((response) => response.successful),
        catchError((error) => {
          console.error('Error deleting application:', error);
          return of(error);
        })
      );
  }
}
