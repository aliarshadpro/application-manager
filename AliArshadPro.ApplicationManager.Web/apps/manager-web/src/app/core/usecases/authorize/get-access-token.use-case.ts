import { inject, Injectable } from '@angular/core';
import { TokenAuthorizeRequest } from '../../domain/requests/authorize';
import { AuthorizeToken } from '../../domain/models';
import { AuthorizeRepository } from '../../repositories';
import { UseCase } from '../../base/use-case';
import { Observable } from 'rxjs';

@Injectable()
export class GetAccessTokenUseCase
  implements UseCase<TokenAuthorizeRequest, AuthorizeToken>
{
  readonly authorizeRepository: AuthorizeRepository =
    inject(AuthorizeRepository);

  execute(request: TokenAuthorizeRequest): Observable<AuthorizeToken> {
    return this.authorizeRepository.getAccessToken(
      request.username,
      request.password
    );
  }
}
