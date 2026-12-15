import { HttpErrorResponse } from '@angular/common/http';
import { ApiError } from './models';

export const NETWORK_ERROR_MESSAGE = 'Cannot reach the server. Check that the API is running and try again.';
const GENERIC_ERROR_MESSAGE = 'Something went wrong. Please try again.';

/**
 * Turns an API error into a sentence for the user.
 * Handles both ProblemDetails (`detail`) and ValidationProblemDetails (`errors`).
 */
export function extractMessage(err: unknown, fallback = GENERIC_ERROR_MESSAGE): string {
  if (!(err instanceof HttpErrorResponse)) {
    return fallback;
  }
  if (err.status === 0) {
    return NETWORK_ERROR_MESSAGE;
  }

  const body = err.error as ApiError | string | null;
  if (body && typeof body === 'object') {
    if (body.detail) {
      return body.detail;
    }
    if (body.errors) {
      const messages = Object.values(body.errors).flat().filter(Boolean);
      if (messages.length > 0) {
        return messages.join(' ');
      }
    }
    if (body.title) {
      return body.title;
    }
  }
  return fallback;
}
