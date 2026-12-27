import { HttpParams } from '@angular/common/http';
import { BasePagedRequest } from '../../core/domain/requests/base';

export function prepareRemoteUrl(apiUrl: string): string {
  return `${process.env['NX_API_TARGET']}${apiUrl}`;
}

export function prepareDefaultQueryParams(pagedRequest: BasePagedRequest) {
  const params: HttpParams = new HttpParams()
    .set('page_number', pagedRequest.pageNumber)
    .set('page_size', pagedRequest.pageSize);

  if (pagedRequest.sortBy) {
    params.append('sort_by', pagedRequest.sortBy);
  }

  if (pagedRequest.order) {
    params.append('order', pagedRequest.order);
  }

  if (pagedRequest.search) {
    params.append('search', pagedRequest.search);
  }

  return params;
}
