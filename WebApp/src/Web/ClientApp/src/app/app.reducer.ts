import { ActionReducerMap } from "@ngrx/store";
import { AppState } from "./app.state";

import { counterReducer } from "./counter/counter.reducer";
import { authReducer } from "./core/auth/auth.reducer";

export const appReducer: ActionReducerMap<AppState> = {
  count: counterReducer,
  auth: authReducer
}
