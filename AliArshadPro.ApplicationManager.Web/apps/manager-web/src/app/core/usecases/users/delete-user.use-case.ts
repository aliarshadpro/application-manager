import { UseCase } from '../../base/use-case';
import { UsersRepository } from '../../repositories';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable()
export class DeleteUserUseCase implements UseCase<string, boolean> {
  private readonly usersRepository: UsersRepository =
    inject(UsersRepository);

  execute(userId: string): Observable<boolean> {
    return this.usersRepository.deleteUser(userId);
  }
}
