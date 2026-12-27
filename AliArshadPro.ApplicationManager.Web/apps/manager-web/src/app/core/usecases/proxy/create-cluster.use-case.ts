import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { Observable } from 'rxjs';
import { ProxyCluster } from '../../domain/models';
import { ProxyRepository } from '../../repositories/proxy.repository';

@Injectable()
export class CreateClusterUseCase
  implements UseCase<Partial<ProxyCluster>, ProxyCluster>
{
  private readonly repo: ProxyRepository = inject(ProxyRepository);

  execute(params: Partial<ProxyCluster>): Observable<ProxyCluster> {
    return this.repo.createCluster(params);
  }
}
