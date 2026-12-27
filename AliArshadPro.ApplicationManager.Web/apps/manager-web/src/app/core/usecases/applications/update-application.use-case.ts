import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { UpdateApplicationRequest } from '../../domain/requests/applications';
import { Application } from '../../domain/models';
import { ApplicationsRepository } from '../../repositories';
import { Observable } from 'rxjs';

@Injectable()
export class UpdateApplicationUseCase
  implements UseCase<UpdateApplicationRequest, Application>
{
  private readonly applicationsRepository: ApplicationsRepository =
    inject(ApplicationsRepository);

  execute(application: UpdateApplicationRequest): Observable<Application> {
    return this.applicationsRepository.updateApplication(application);
  }
}
