import { Observable } from 'rxjs';
import { ProxyCluster, ProxyRoute } from '../domain/models';

export abstract class ProxyRepository {
  // Clusters
  abstract getClusters(): Observable<ProxyCluster[]>;
  abstract getCluster(id: string): Observable<ProxyCluster>;
  abstract createCluster(
    payload: Partial<ProxyCluster>
  ): Observable<ProxyCluster>;
  abstract updateCluster(
    id: string,
    payload: Partial<ProxyCluster>
  ): Observable<ProxyCluster>;
  abstract deleteCluster(id: string): Observable<boolean>;

  // Routes
  abstract getRoutes(): Observable<ProxyRoute[]>;
  abstract getRoute(id: string): Observable<ProxyRoute>;
  abstract createRoute(payload: Partial<ProxyRoute>): Observable<ProxyRoute>;
  abstract updateRoute(
    id: string,
    payload: Partial<ProxyRoute>
  ): Observable<ProxyRoute>;
  abstract deleteRoute(id: string): Observable<boolean>;
}

