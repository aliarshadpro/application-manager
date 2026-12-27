export interface AuthStateModel {
  error: string | null;
  loading: boolean;
}

export const defaultAuthState: AuthStateModel = {
  error: null,
  loading: false,
};
