import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { BasePagedRequest } from '../../domain/requests/base';
import { BasePage, User } from '../../domain/models';
import { UsersRepository } from '../../repositories';
import { Observable } from 'rxjs';

@Injectable()
export class GetUsersUseCase
  implements UseCase<BasePagedRequest, BasePage<User>>
{
  private readonly usersRepository: UsersRepository =
    inject(UsersRepository);

  execute(params: BasePagedRequest): Observable<BasePage<User>> {
    return this.usersRepository.getUsers(params);
  }
}
