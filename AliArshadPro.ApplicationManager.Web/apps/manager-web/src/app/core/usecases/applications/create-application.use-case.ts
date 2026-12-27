import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { CreateApplicationRequest } from '../../domain/requests/applications';
import { ApplicationsRepository } from '../../repositories';
import { Observable } from 'rxjs';

@Injectable()
export class CreateApplicationUseCase
  implements UseCase<CreateApplicationRequest, boolean>
{
  private readonly applicationsRepository: ApplicationsRepository =
    inject(ApplicationsRepository);

  execute(application: CreateApplicationRequest): Observable<boolean> {
    return this.applicationsRepository.createApplication(application);
  }
}
