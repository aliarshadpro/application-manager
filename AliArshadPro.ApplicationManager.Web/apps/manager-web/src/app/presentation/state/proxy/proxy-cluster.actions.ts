import { ProxyCluster } from '../../../core/domain/models';

export class GetProxyClusters {
  static readonly type = '[Proxy] Get Clusters';
}

export class GetProxyCluster {
  static readonly type = '[Proxy] Get Cluster';
  constructor(public payload: string) {}
}

export class CreateProxyCluster {
  static readonly type = '[Proxy] Create Cluster';
  constructor(public payload: Partial<ProxyCluster>) {}
}

export class UpdateProxyCluster {
  static readonly type = '[Proxy] Update Cluster';
  constructor(public payload: { id: string; payload: Partial<ProxyCluster> }) {}
}

export class DeleteProxyCluster {
  static readonly type = '[Proxy] Delete Cluster';
  constructor(public payload: string) {}
}

export class SetSelectedProxyCluster {
  static readonly type = '[Proxy] Set Selected Cluster';
  constructor(public payload: ProxyCluster | null) {}
}

export class SetOperationSuccess {
  static readonly type = '[Proxy] Set Operation Success';
  constructor(public payload: boolean | null) {}
}
