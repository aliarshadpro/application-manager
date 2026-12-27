import { Mapper } from '../../../../core/base/utils/mapper';
import { AuthorizeRestEntity } from './authorize-rest.entity';
import { AuthorizeToken } from '../../../../core/domain/models';

export class AuthorizeRestRepositoryMapper
  implements Mapper<AuthorizeRestEntity, AuthorizeToken>
{
  map(param: AuthorizeRestEntity): AuthorizeToken {
    return {
      token: param.access_token,
      tokenType: param.token_type,
      expiresIn: param.expires_in,
      scope: param.scope,
      refreshToken: param.refresh_token,
    };
  }
}
