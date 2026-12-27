export interface BasePagedRequest {
  pageNumber: number; // required
  pageSize: number; // required
  search?: string; // optional
  sortBy?: string; // optional
  order?: string; // optional
}
