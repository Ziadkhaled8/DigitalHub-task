import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, effect, inject, input, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { BookingsService } from '../core/bookings.service';
import { extractMessage } from '../core/error-message';
import { Booking } from '../core/models';
import { OFFICE_RULES, slotValidator } from '../core/slot-validator';
import { combineLocal, toDateInputValue } from '../core/time';

@Component({
  selector: 'app-booking-form',
  imports: [ReactiveFormsModule, DatePipe],
  templateUrl: './booking-form.html',
  styleUrl: './booking-form.css',
})
export class BookingForm {
  private readonly bookingsService = inject(BookingsService);
  private readonly destroyRef = inject(DestroyRef);

  readonly roomId = input.required<number>();
  /** The day currently shown in the schedule; the form follows it. */
  readonly date = input.required<string>();

  /** Emitted after a booking is created. */
  readonly booked = output<Booking>();
  /** Emitted when the API reports the slot was taken, so the schedule can refresh. */
  readonly conflict = output<void>();

  protected readonly rules = OFFICE_RULES;
  protected readonly submitting = signal(false);
  protected readonly serverError = signal<string | null>(null);
  protected readonly lastBooking = signal<Booking | null>(null);

  protected readonly form = inject(FormBuilder).nonNullable.group(
    {
      title: ['', [Validators.required, Validators.maxLength(200)]],
      bookedBy: ['', [Validators.required, Validators.maxLength(100)]],
      bookedByEmail: ['', [Validators.required, Validators.email, Validators.maxLength(200)]],
      date: ['', Validators.required],
      startTime: ['', Validators.required],
      endTime: ['', Validators.required],
    },
    { validators: slotValidator() },
  );

  constructor() {
    effect(() => this.form.controls.date.setValue(this.date()));
  }

  protected showError(name: keyof typeof this.form.controls): boolean {
    const control = this.form.controls[name];
    return control.invalid && (control.touched || control.dirty);
  }

  protected get slotError(): string | null {
    const timesTouched = this.form.controls.startTime.touched && this.form.controls.endTime.touched;
    return timesTouched ? (this.form.errors?.['slot'] ?? null) : null;
  }

  protected submit(): void {
    this.serverError.set(null);
    this.lastBooking.set(null);
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const start = combineLocal(value.date, value.startTime)!;
    const end = combineLocal(value.date, value.endTime)!;

    this.submitting.set(true);
    this.bookingsService
      .create({
        roomId: this.roomId(),
        title: value.title.trim(),
        bookedBy: value.bookedBy.trim(),
        bookedByEmail: value.bookedByEmail.trim(),
        startTime: start.toISOString(),
        endTime: end.toISOString(),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (booking) => {
          this.submitting.set(false);
          this.lastBooking.set(booking);
          this.form.reset({
            bookedBy: value.bookedBy,
            bookedByEmail: value.bookedByEmail,
            date: toDateInputValue(new Date(booking.startTime)),
          });
          this.booked.emit(booking);
        },
        error: (err: unknown) => {
          this.submitting.set(false);
          this.serverError.set(extractMessage(err, 'Could not create the booking.'));
          if (err instanceof HttpErrorResponse && err.status === 409) {
            this.conflict.emit();
          }
        },
      });
  }
}
