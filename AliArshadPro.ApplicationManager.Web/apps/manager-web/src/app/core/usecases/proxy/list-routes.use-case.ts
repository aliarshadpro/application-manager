import { inject, Injectable } from '@angular/core';
import { UseCase } from '../../base/use-case';
import { Observable } from 'rxjs';
import { ProxyRoute } from '../../domain/models';
import { ProxyRepository } from '../../repositories/proxy.repository';

@Injectable()
export class ListRoutesUseCase implements UseCase<void, ProxyRoute[]> {
  private readonly repo: ProxyRepository = inject(ProxyRepository);

  execute(): Observable<ProxyRoute[]> {
    return this.repo.getRoutes();
  }
}

