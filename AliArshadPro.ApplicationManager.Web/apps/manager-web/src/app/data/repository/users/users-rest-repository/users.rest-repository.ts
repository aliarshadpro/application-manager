import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { UsersRepository } from '../../../../core/repositories';
import { BasePagedRequest } from '../../../../core/domain/requests/base';
import { BasePage, CurrentUser, User } from '../../../../core/domain/models';
import {
  CreateUserRequest,
  UpdateUserRequest,
} from '../../../../core/domain/requests/users';
import { BasePagedResponse, BaseResponse } from '../../../utils/base-entities';
import {
  prepareDefaultQueryParams,
  prepareRemoteUrl,
} from '../../../utils/helper.functions';
import { UsersRestApiUrl } from './users-rest.apiUrl';
import { catchError, map } from 'rxjs/operators';
import { CurrentUserRestEntity, UserRestEntity } from './users-rest.entity';
import {
  CurrentUserRestRepositoryMapper,
  UsersRestRepositoryMapper,
} from './users.rest-repository-mapper';
import {
  CreateUserRestRequestMapper,
  UpdateUserRestRequestMapper,
} from './users-rest-request.mapper';

@Injectable()
export class UsersRestRepository implements UsersRepository {
  getUsers(request: BasePagedRequest): Observable<BasePage<User>> {
    const mapper = new UsersRestRepositoryMapper();

    return this.httpClient
      .get<BaseResponse<BasePagedResponse<UserRestEntity>>>(
        prepareRemoteUrl(UsersRestApiUrl.Users),
        {
          params: prepareDefaultQueryParams(request),
        }
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error fetching users:', error);
          return of(error); // Safe fallback
        }),
        map((page) => {
          const users = page.data.map((entity: UserRestEntity) =>
            mapper.map(entity)
          );
          return {
            data: users,
            totalRecords: page.totalRecords,
          } as BasePage<User>;
        })
      );
  }

  getUser(id: string): Observable<User> {
    const mapper = new UsersRestRepositoryMapper();

    return this.httpClient
      .get<BaseResponse<UserRestEntity>>(
        `${prepareRemoteUrl(UsersRestApiUrl.Users)}/${id}`
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error fetching user:', error);
          return of(error); // Return an observable with a default value or handle the error as needed
        })
      )
      .pipe(map(mapper.map));
  }

  createUser(user: CreateUserRequest): Observable<boolean> {
    const requestMapper = new CreateUserRestRequestMapper();
    const createUserRestRequest = requestMapper.map(user);

    return this.httpClient
      .post<BaseResponse<UserRestEntity>>(
        prepareRemoteUrl(UsersRestApiUrl.Users),
        createUserRestRequest
      )
      .pipe(
        map((response) => response.successful),
        catchError((error) => {
          console.error('Error creating user:', error);
          return of(error); // Return an observable with a default value or handle the error as needed
        })
      );
  }

  updateUser(user: UpdateUserRequest): Observable<User> {
    const requestMapper = new UpdateUserRestRequestMapper();
    const responseMapper = new UsersRestRepositoryMapper();
    const updateUserRestRequest = requestMapper.map(user);

    return this.httpClient
      .put<BaseResponse<UserRestEntity>>(
        `${prepareRemoteUrl(UsersRestApiUrl.Users)}/${user.id}`,
        updateUserRestRequest
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error updating user:', error);
          return of(error); // Return an observable with a default value or handle the error as needed
        })
      )
      .pipe(map(responseMapper.map));
  }

  getUserProfile(): Observable<CurrentUser> {
    const mapper = new CurrentUserRestRepositoryMapper();

    return this.httpClient
      .get<BaseResponse<CurrentUserRestEntity>>(
        prepareRemoteUrl(UsersRestApiUrl.UserProfile)
      )
      .pipe(
        map((response) => response.result),
        catchError((error) => {
          console.error('Error fetching user profile:', error);
          return of(error); // Return an observable with a default value or handle the error as needed
        })
      )
      .pipe(map(mapper.map));
  }

  deleteUser(id: string): Observable<boolean> {
    return this.httpClient
      .delete<BaseResponse<boolean>>(
        `${prepareRemoteUrl(UsersRestApiUrl.Users)}/${id}`
      )
      .pipe(
        map((response) => response.successful),
        catchError((error) => {
          console.error('Error deleting user:', error);
          return of(error); // Return an observable with a default value or handle the error as needed
        })
      );
  }

  private readonly httpClient: HttpClient = inject(HttpClient);
}
