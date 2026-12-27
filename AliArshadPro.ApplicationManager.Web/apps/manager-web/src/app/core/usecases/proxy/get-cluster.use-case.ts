import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { ProxyCluster } from '../../domain/models';
import { ProxyRepository } from '../../repositories/proxy.repository';

@Injectable()
export class GetClusterUseCase implements UseCase<string, ProxyCluster> {
  private readonly repo: ProxyRepository = inject(ProxyRepository);

  execute(id: string) {
    return this.repo.getCluster(id);
  }
}
