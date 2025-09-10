import { AuthState } from "./core/auth/auth.model";

export interface AppState {
  count: number;
  auth: AuthState;
}
