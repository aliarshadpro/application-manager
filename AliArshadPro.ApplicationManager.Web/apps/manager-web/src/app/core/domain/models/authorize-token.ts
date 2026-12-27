export class AuthorizeToken {
  token: string;
  expiresIn: number;
  tokenType: string;
  scope?: string;
  refreshToken?: string;

  constructor() {
    this.token = '';
    this.expiresIn = 0;
    this.tokenType = '';
    this.scope = '';
    this.refreshToken = undefined;
  }
}
