import { HttpErrorResponse } from '@angular/common/http';
import { extractMessage, NETWORK_ERROR_MESSAGE } from './error-message';

describe('extractMessage', () => {
  it('uses ProblemDetails.detail', () => {
    const err = new HttpErrorResponse({ status: 409, error: { title: 'Booking conflict', detail: 'Nile is already booked.' } });
    expect(extractMessage(err)).toBe('Nile is already booked.');
  });

  it('flattens ValidationProblemDetails.errors', () => {
    const err = new HttpErrorResponse({
      status: 400,
      error: { title: 'One or more validation errors occurred.', errors: { Title: ['Title is required.'], Email: ['Bad email.'] } },
    });
    expect(extractMessage(err)).toBe('Title is required. Bad email.');
  });

  it('reports network failures', () => {
    expect(extractMessage(new HttpErrorResponse({ status: 0 }))).toBe(NETWORK_ERROR_MESSAGE);
  });

  it('falls back when the body has nothing useful', () => {
    expect(extractMessage(new HttpErrorResponse({ status: 500, error: 'boom' }), 'Fallback')).toBe('Fallback');
  });
});
