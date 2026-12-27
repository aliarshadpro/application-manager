export interface BaseResponse<Type> {
  successful: boolean;
  message: string;
  result: Type;
}
