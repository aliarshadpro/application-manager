import { CurrentUser } from '../../domain/models';
import { UseCase } from '../../base/use-case';
import { Observable } from 'rxjs';
import { UsersRepository } from '../../repositories';
import { inject, Injectable } from '@angular/core';

@Injectable()
export class GetUserProfileUseCase implements UseCase<void, CurrentUser> {
  private readonly usersRepository: UsersRepository = inject(UsersRepository);

  execute(): Observable<CurrentUser> {
    return this.usersRepository.getUserProfile();
  }
}
