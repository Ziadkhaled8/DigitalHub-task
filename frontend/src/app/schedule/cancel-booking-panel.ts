import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, input, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { BookingsService } from '../core/bookings.service';
import { extractMessage } from '../core/error-message';
import { Booking } from '../core/models';

/** Cancel button that expands into an inline confirmation asking for the booker's email. */
@Component({
  selector: 'app-cancel-booking-panel',
  imports: [ReactiveFormsModule],
  templateUrl: './cancel-booking-panel.html',
  styleUrl: './cancel-booking-panel.css',
})
export class CancelBookingPanel {
  private readonly bookingsService = inject(BookingsService);
  private readonly destroyRef = inject(DestroyRef);

  readonly booking = input.required<Booking>();
  /** Emitted when the booking was cancelled or turned out to be gone already. */
  readonly changed = output<void>();

  protected readonly open = signal(false);
  protected readonly submitting = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly form = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
  });

  private get email(): FormControl<string> {
    return this.form.controls.email;
  }

  protected show(): void {
    this.open.set(true);
  }

  protected back(): void {
    this.open.set(false);
    this.error.set(null);
    this.email.reset();
  }

  protected confirm(): void {
    this.error.set(null);
    if (this.email.invalid) {
      this.email.markAsTouched();
      this.error.set('Enter the email address used to make this booking.');
      return;
    }

    this.submitting.set(true);
    this.bookingsService
      .cancel(this.booking().id, this.email.value.trim())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.submitting.set(false);
          this.changed.emit();
        },
        error: (err: unknown) => {
          this.submitting.set(false);
          this.error.set(this.messageFor(err));
          if (err instanceof HttpErrorResponse && err.status === 404) {
            this.changed.emit();
          }
        },
      });
  }

  private messageFor(err: unknown): string {
    if (err instanceof HttpErrorResponse) {
      switch (err.status) {
        case 403:
          return "That email doesn't match this booking.";
        case 404:
          return 'This booking no longer exists.';
      }
    }
    return extractMessage(err, 'Could not cancel the booking.');
  }
}
