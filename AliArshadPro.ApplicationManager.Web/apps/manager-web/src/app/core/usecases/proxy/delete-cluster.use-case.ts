import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { ProxyRepository } from '../../repositories/proxy.repository';

@Injectable()
export class DeleteClusterUseCase implements UseCase<string, boolean> {
  private readonly repo: ProxyRepository = inject(ProxyRepository);

  execute(id: string) {
    return this.repo.deleteCluster(id);
  }
}
