import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { AuthorizeRepository } from '../../../../core/repositories';
import { AuthorizeToken } from '../../../../core/domain/models';
import { catchError, Observable } from 'rxjs';
import { prepareRemoteUrl } from '../../../utils/helper.functions';
import { AuthorizeRestApiUrl } from './authorize-rest.apiUrl';
import { AuthorizeRestEntity } from './authorize-rest.entity';
import { AuthorizeRestRepositoryMapper } from './authorize.rest-repository-mapper';
import { map } from 'rxjs/operators';

@Injectable()
export class AuthorizeRestRepository implements AuthorizeRepository {
  private readonly httpClient: HttpClient = inject(HttpClient);

  public getAccessToken(
    username: string,
    password: string,
  ): Observable<AuthorizeToken> {
    const body = new URLSearchParams();
    body.set('grant_type', 'password');
    body.set('username', username);
    body.set('password', password);
    body.set('client_id', process.env['NX_CLIENT_ID'] ?? '');
    body.set('client_secret', process.env['NX_CLIENT_SECRET'] ?? '');

    const headers = new HttpHeaders({
      'Content-Type': 'application/x-www-form-urlencoded',
    });

    const mapper = new AuthorizeRestRepositoryMapper();

    return this.httpClient
      .post<AuthorizeRestEntity>(
        prepareRemoteUrl(AuthorizeRestApiUrl.TokenAuthorize),
        body.toString(),
        {
          headers,
        },
      )
      .pipe(
        map((response) => mapper.map(response)),
        catchError((error) => {
          console.error('ErrorComponent getting authorization token:', error);
          throw error;
        }),
      );
  }
}
