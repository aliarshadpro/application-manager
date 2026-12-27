import { BasePagedRequest } from '../domain/requests/base';
import { BasePage, CurrentUser, User } from '../domain/models';
import { Observable } from 'rxjs';
import { CreateUserRequest, UpdateUserRequest } from '../domain/requests/users';

export abstract class UsersRepository {
  abstract getUsers(request: BasePagedRequest): Observable<BasePage<User>>;

  abstract getUser(id: string): Observable<User>;

  abstract getUserProfile(): Observable<CurrentUser>;

  abstract createUser(user: CreateUserRequest): Observable<boolean>;

  abstract updateUser(user: UpdateUserRequest): Observable<User>;

  abstract deleteUser(id: string): Observable<boolean>;
}
