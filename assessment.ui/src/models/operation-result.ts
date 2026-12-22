export type OperationResult<T = void> = {
  success: boolean;
  message: string | null;
  data?: T;
}