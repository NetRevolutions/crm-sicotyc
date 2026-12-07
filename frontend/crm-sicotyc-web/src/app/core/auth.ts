import { inject } from '@angular/core';
import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { CanActivateChildFn, Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from './services/auth.service';

export const authGuard: CanActivateChildFn = () =>
  inject(AuthService).token() ? true : inject(Router).createUrlTree(['/login']);

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  if (!request.url.startsWith('/api/')) return next(request);
  const auth = inject(AuthService);
  const token = auth.token();
  const authenticated = request.url !== '/api/auth/login' && !!token;
  return next(authenticated
    ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } }) : request
  ).pipe(catchError((error: HttpErrorResponse) => {
    if (error.status === 401 && authenticated) auth.logout();
    return throwError(() => error);
  }));
};
