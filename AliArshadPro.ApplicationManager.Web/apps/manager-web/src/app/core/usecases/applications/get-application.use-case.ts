import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { Application } from '../../domain/models';
import { ApplicationsRepository } from '../../repositories';
import { Observable } from 'rxjs';

@Injectable()
export class GetApplicationUseCase implements UseCase<string, Application> {
  private readonly applicationsRepository: ApplicationsRepository =
    inject(ApplicationsRepository);

  execute(id: string): Observable<Application> {
    return this.applicationsRepository.getApplication(id);
  }
}
