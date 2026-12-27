import { ProxyRoute } from '../../../core/domain/models';

export class GetProxyRoutes {
  static readonly type = '[Proxy] Get Routes';
}

export class SetSelectedProxyRoute {
  static readonly type = '[Proxy] Set Selected Route';
  constructor(public payload: ProxyRoute | null) {}
}
