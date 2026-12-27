import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { BasePagedRequest } from '../../domain/requests/base';
import { Application, BasePage } from '../../domain/models';
import { ApplicationsRepository } from '../../repositories';
import { Observable } from 'rxjs';

@Injectable()
export class GetApplicationsUseCase
  implements UseCase<BasePagedRequest, BasePage<Application>>
{
  private readonly applicationsRepository: ApplicationsRepository =
    inject(ApplicationsRepository);

  execute(params: BasePagedRequest): Observable<BasePage<Application>> {
    return this.applicationsRepository.getApplications(params);
  }
}
