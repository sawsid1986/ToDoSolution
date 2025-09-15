import { Component } from '@angular/core';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { AppState } from '../app.state';
import { login, logout } from '../core/auth/auth.actions';
import { selectIsAuthenticated, selectUsername } from '../core/auth/auth.selectors';
import { TokenClient, AuthenticateRequest } from '../core/services/web-api-client';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html'
})
export class LoginComponent {
  username = '';
  password = '';
  loading = false;
  error: string | null = null;
  isAuthenticated$!: Observable<boolean>;
  userName$!: Observable<string>;

  constructor(private store: Store<AppState>, private client: TokenClient) {
    this.isAuthenticated$ = this.store.select(selectIsAuthenticated);
    this.userName$ = this.store.select(selectUsername);
  }

  onSubmit() {
    this.client
      .authenticate(new AuthenticateRequest({ userName: this.username, password: this.password }))
      .subscribe({
        next: result => {
          this.store.dispatch(login({
            username: this.username, token: result
          }));
          this.loading = false;
          this.error = null;
        },
        error: error => {
          this.error = 'Login failed. Please check your credentials.';
          this.loading = false;
        }
      });    
  }

  logoutUser() {
    this.store.dispatch(logout());
    this.username = '';
    this.password = '';
  }
}
