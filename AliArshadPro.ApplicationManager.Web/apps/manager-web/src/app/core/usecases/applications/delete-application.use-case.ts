import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { ApplicationsRepository } from '../../repositories';
import { Observable } from 'rxjs';

@Injectable()
export class DeleteApplicationUseCase implements UseCase<string, boolean> {
  private readonly applicationsRepository: ApplicationsRepository =
    inject(ApplicationsRepository);

  execute(id: string): Observable<boolean> {
    return this.applicationsRepository.deleteApplication(id);
  }
}
