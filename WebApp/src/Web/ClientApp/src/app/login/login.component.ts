import { Component } from '@angular/core';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { AppState } from '../app.state';
import { login, logout } from '../core/auth/auth.actions';
import { selectIsAuthenticated,selectUsername } from '../core/auth/auth.selectors';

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

  constructor(private store: Store<AppState>) {
    this.isAuthenticated$ = this.store.select(selectIsAuthenticated);
    this.userName$ = this.store.select(selectUsername);
  }

  onSubmit() {    
    this.store.dispatch(login({
      username: this.username, password:this.password
    }));
  }

  logoutUser() {
    this.store.dispatch(logout());
    this.username = '';
    this.password = '';
  }
}
