export interface BasePagedResponse<Type> {
  data: Type[];
  totalRecords: number;
}
