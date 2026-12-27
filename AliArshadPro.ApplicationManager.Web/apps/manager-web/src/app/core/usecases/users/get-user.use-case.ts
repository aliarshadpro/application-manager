import { User } from '../../domain/models';
import { UseCase } from '../../base/use-case';
import { Observable } from 'rxjs';
import { UsersRepository } from '../../repositories';
import { inject, Injectable } from '@angular/core';

@Injectable()
export class GetUserUseCase implements UseCase<string, User> {
  private readonly usersRepository: UsersRepository =
    inject(UsersRepository);

  execute(params: string): Observable<User> {
    return this.usersRepository.getUser(params);
  }
}
