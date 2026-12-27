import { UseCase } from '../../base/use-case';
import { UpdateUserRequest } from '../../domain/requests/users';
import { User } from '../../domain/models';
import { UsersRepository } from '../../repositories';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable()
export class UpdateUserUseCase implements UseCase<UpdateUserRequest, User> {
  private readonly usersRepository: UsersRepository = inject(UsersRepository);

  execute(params: UpdateUserRequest): Observable<User> {
    return this.usersRepository.updateUser(params);
  }
}
