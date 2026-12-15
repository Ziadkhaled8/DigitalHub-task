import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { extractMessage } from '../core/error-message';
import { Room } from '../core/models';
import { RoomsService } from '../core/rooms.service';
import { OFFICE_RULES, slotValidator } from '../core/slot-validator';
import { combineLocal, todayDateInputValue } from '../core/time';

@Component({
  selector: 'app-availability-page',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './availability-page.html',
  styleUrl: './availability-page.css',
})
export class AvailabilityPage {
  private readonly roomsService = inject(RoomsService);
  private readonly destroyRef = inject(DestroyRef);
  private searchRequest?: Subscription;

  protected readonly rules = OFFICE_RULES;
  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);
  /** Null until the first search has completed. */
  protected readonly results = signal<Room[] | null>(null);

  protected readonly form = inject(FormBuilder).nonNullable.group(
    {
      date: [todayDateInputValue(), Validators.required],
      startTime: ['', Validators.required],
      endTime: ['', Validators.required],
      minCapacity: [1, [Validators.required, Validators.min(1)]],
    },
    { validators: slotValidator() },
  );

  protected get slotError(): string | null {
    const timesTouched = this.form.controls.startTime.touched && this.form.controls.endTime.touched;
    return timesTouched ? (this.form.errors?.['slot'] ?? null) : null;
  }

  protected search(): void {
    this.error.set(null);
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const start = combineLocal(value.date, value.startTime)!;
    const end = combineLocal(value.date, value.endTime)!;

    this.searchRequest?.unsubscribe();
    this.loading.set(true);
    this.searchRequest = this.roomsService
      .getAvailable(start.toISOString(), end.toISOString(), value.minCapacity)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (rooms) => {
          this.results.set(rooms);
          this.loading.set(false);
        },
        error: (err) => {
          this.results.set(null);
          this.error.set(extractMessage(err, 'Could not search for free rooms.'));
          this.loading.set(false);
        },
      });
  }
}
