//write interceptor to pass bearer token if it is present in the store
import { Injectable } from '@angular/core';
import { HttpEvent, HttpHandler, HttpInterceptor, HttpRequest } from '@angular/common/http';
import { Router } from '@angular/router'
import { Store } from '@ngrx/store';
import { Observable, catchError, empty, throwError, firstValueFrom, take, switchMap } from 'rxjs';
import { AppState } from '../../app.state';
import { selectToken, selectUsername } from './auth.selectors';
import { logout } from './auth.actions';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  constructor(private store: Store<AppState>, private router: Router) { }

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    return this.store.select(selectToken).pipe(
      take(1),
      switchMap((token) => {
        request = request.clone({
          setHeaders: {
            Authorization: `Bearer ${token}`
          }
        });

        return next.handle(request).pipe(
          catchError((err, caught) => {
            if (err.status === 401) {
              this.store.dispatch(logout());
              this.router.navigate(['/login']);
            }
            return throwError(err);
          })
        );
      })
    );
  }
}
