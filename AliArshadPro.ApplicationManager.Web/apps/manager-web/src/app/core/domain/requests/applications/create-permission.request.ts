import { HttpVerb } from '../../enums/http-verb.enum';

export class CreatePermissionRequest {
  name: string;
  value: string;
  apiEndpoint: string;
  httpVerb: HttpVerb;

  constructor() {
    this.name = '';
    this.value = '';
    this.apiEndpoint = '';
    this.httpVerb = HttpVerb.Get;
  }
}