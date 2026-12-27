import { Mapper } from '../../../../core/base/utils/mapper';
import { ProxyCluster, ProxyRoute } from '../../../../core/domain/models';
import {
  ProxyClusterRestEntity,
  ProxyRouteRestEntity,
} from './proxy-rest.entity';

export class ProxyClusterRestRepositoryMapper
  implements Mapper<ProxyClusterRestEntity, ProxyCluster>
{
  map(src: ProxyClusterRestEntity): ProxyCluster {
    return {
      id: src.id,
      name: src.name,
      destinationAddress: src.destinationAddress,
      swaggerPrefixPath: src.swaggerPrefixPath ?? null,
      swaggerMetadataPath: src.swaggerMetadataPath ?? null,
      exposeSwagger: src.exposeSwagger,
    };
  }
}

export class ProxyRouteRestRepositoryMapper implements Mapper<ProxyRouteRestEntity, ProxyRoute> {
  map(src: ProxyRouteRestEntity): ProxyRoute {
    return {
      id: src.id,
      routeKey: src.routeKey,
      serviceId: src.serviceId,
      clusterId: src.clusterId,
      matchPath: src.matchPath,
      methods: src.methods ?? null,
      pathPrefixToRemove: src.pathPrefixToRemove ?? null,
      order: src.order,
      isPublished: src.isPublished,
    };
  }
}

