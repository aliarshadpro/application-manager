export interface ProxyClusterRestEntity {
  id: string;
  name: string;
  destinationAddress: string;
  swaggerPrefixPath?: string | null;
  swaggerMetadataPath?: string | null;
  exposeSwagger: boolean;
}

export interface ProxyRouteRestEntity {
  id: string;
  routeKey: string;
  serviceId: string;
  clusterId: string;
  matchPath: string;
  methods?: string[] | null;
  pathPrefixToRemove?: string | null;
  order: number;
  isPublished: boolean;
}

