import { AuthorizeToken } from '../domain/models';
import { Observable } from 'rxjs';

export abstract class AuthorizeRepository {
  public abstract getAccessToken(
    username: string,
    password: string
  ): Observable<AuthorizeToken>;
}
