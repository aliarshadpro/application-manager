import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { ProxyRepository } from '../../../../core/repositories/proxy.repository';
import { ProxyCluster, ProxyRoute } from '../../../../core/domain/models';
import { BaseResponse } from '../../../utils/base-entities';
import { prepareRemoteUrl } from '../../../utils/helper.functions';
import { ProxyRestApiUrl } from './proxy-rest.apiUrl';
import {
  ProxyClusterRestEntity,
  ProxyRouteRestEntity,
} from './proxy-rest.entity';
import {
  ProxyClusterRestRepositoryMapper,
  ProxyRouteRestRepositoryMapper,
} from './proxy.rest-repository-mapper';

@Injectable()
export class ProxyRestRepository implements ProxyRepository {
  private readonly httpClient: HttpClient = inject(HttpClient);

  // Clusters
  getClusters(): Observable<ProxyCluster[]> {
    const mapper = new ProxyClusterRestRepositoryMapper();
    return this.httpClient
      .get<BaseResponse<ProxyClusterRestEntity[]>>(
        prepareRemoteUrl(ProxyRestApiUrl.Clusters)
      )
      .pipe(
        map((r) => r.result.map((e) => mapper.map(e))),
        catchError((error) => {
          console.error('Error fetching clusters:', error);
          return of([]);
        })
      );
  }

  getCluster(id: string): Observable<ProxyCluster> {
    const mapper = new ProxyClusterRestRepositoryMapper();
    return this.httpClient
      .get<BaseResponse<ProxyClusterRestEntity>>(
        `${prepareRemoteUrl(ProxyRestApiUrl.Clusters)}/${id}`
      )
      .pipe(map((r) => mapper.map(r.result)));
  }

  createCluster(payload: Partial<ProxyCluster>): Observable<ProxyCluster> {
    return this.httpClient
      .post<BaseResponse<ProxyClusterRestEntity>>(
        prepareRemoteUrl(ProxyRestApiUrl.Clusters),
        {
          name: payload.name,
          destinationAddress: payload.destinationAddress,
          swaggerPrefixPath: payload.swaggerPrefixPath,
          swaggerMetadataPath: payload.swaggerMetadataPath,
          exposeSwagger: payload.exposeSwagger ?? true,
        }
      )
      .pipe(map((r) => new ProxyClusterRestRepositoryMapper().map(r.result)));
  }

  updateCluster(
    id: string,
    payload: Partial<ProxyCluster>
  ): Observable<ProxyCluster> {
    return this.httpClient
      .put<BaseResponse<ProxyClusterRestEntity>>(
        `${prepareRemoteUrl(ProxyRestApiUrl.Clusters)}/${id}`,
        {
          name: payload.name,
          destinationAddress: payload.destinationAddress,
          swaggerPrefixPath: payload.swaggerPrefixPath,
          swaggerMetadataPath: payload.swaggerMetadataPath,
          exposeSwagger: payload.exposeSwagger,
        }
      )
      .pipe(map((r) => new ProxyClusterRestRepositoryMapper().map(r.result)));
  }

  deleteCluster(id: string): Observable<boolean> {
    return this.httpClient
      .delete<BaseResponse<boolean>>(
        `${prepareRemoteUrl(ProxyRestApiUrl.Clusters)}/${id}`
      )
      .pipe(map((r) => r.successful));
  }

  // Routes
  getRoutes(): Observable<ProxyRoute[]> {
    const mapper = new ProxyRouteRestRepositoryMapper();
    return this.httpClient
      .get<BaseResponse<ProxyRouteRestEntity[]>>(
        prepareRemoteUrl(ProxyRestApiUrl.Routes)
      )
      .pipe(
        map((r) => r.result.map((e) => mapper.map(e))),
        catchError((error) => {
          console.error('Error fetching routes:', error);
          return of([]);
        })
      );
  }

  getRoute(id: string): Observable<ProxyRoute> {
    const mapper = new ProxyRouteRestRepositoryMapper();
    return this.httpClient
      .get<BaseResponse<ProxyRouteRestEntity>>(
        `${prepareRemoteUrl(ProxyRestApiUrl.Routes)}/${id}`
      )
      .pipe(map((r) => mapper.map(r.result)));
  }

  createRoute(payload: Partial<ProxyRoute>): Observable<ProxyRoute> {
    return this.httpClient
      .post<BaseResponse<ProxyRouteRestEntity>>(
        prepareRemoteUrl(ProxyRestApiUrl.Routes),
        {
          routeKey: payload.routeKey,
          serviceId: payload.serviceId,
          clusterId: payload.clusterId,
          matchPath: payload.matchPath,
          methods: payload.methods,
          pathPrefixToRemove: payload.pathPrefixToRemove,
          order: payload.order ?? 0,
          isPublished: payload.isPublished ?? true,
        }
      )
      .pipe(map((r) => new ProxyRouteRestRepositoryMapper().map(r.result)));
  }

  updateRoute(
    id: string,
    payload: Partial<ProxyRoute>
  ): Observable<ProxyRoute> {
    return this.httpClient
      .put<BaseResponse<ProxyRouteRestEntity>>(
        `${prepareRemoteUrl(ProxyRestApiUrl.Routes)}/${id}`,
        {
          routeKey: payload.routeKey,
          serviceId: payload.serviceId,
          clusterId: payload.clusterId,
          matchPath: payload.matchPath,
          methods: payload.methods,
          pathPrefixToRemove: payload.pathPrefixToRemove,
          order: payload.order,
          isPublished: payload.isPublished,
        }
      )
      .pipe(map((r) => new ProxyRouteRestRepositoryMapper().map(r.result)));
  }

  deleteRoute(id: string): Observable<boolean> {
    return this.httpClient
      .delete<BaseResponse<boolean>>(
        `${prepareRemoteUrl(ProxyRestApiUrl.Routes)}/${id}`
      )
      .pipe(map((r) => r.successful));
  }
}

