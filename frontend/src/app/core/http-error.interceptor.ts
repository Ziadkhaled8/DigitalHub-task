import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, tap, throwError } from 'rxjs';
import { NETWORK_ERROR_MESSAGE } from './error-message';
import { GlobalErrorService } from './global-error.service';

/**
 * Shows a global banner for failures the user can't fix from the current form
 * (network down, 5xx). 4xx responses pass through so components can show them inline.
 */
export const httpErrorInterceptor: HttpInterceptorFn = (req, next) => {
  const globalError = inject(GlobalErrorService);

  return next(req).pipe(
    tap(() => globalError.clear()),
    catchError((err: unknown) => {
      if (err instanceof HttpErrorResponse) {
        if (err.status === 0) {
          globalError.show(NETWORK_ERROR_MESSAGE);
        } else if (err.status >= 500) {
          globalError.show('The server ran into a problem. Please try again in a moment.');
        }
      }
      return throwError(() => err);
    }),
  );
};
