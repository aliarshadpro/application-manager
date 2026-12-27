import { CreateUserRequest } from '../../domain/requests/users';
import { UseCase } from '../../base/use-case';
import { Observable } from 'rxjs';
import { UsersRepository } from '../../repositories';
import { inject, Injectable } from '@angular/core';

@Injectable()
export class CreateUserUseCase
  implements UseCase<CreateUserRequest, boolean>
{
  private readonly usersRepository: UsersRepository =
    inject(UsersRepository);

  execute(params: CreateUserRequest): Observable<boolean> {
    return this.usersRepository.createUser(params);
  }
}
