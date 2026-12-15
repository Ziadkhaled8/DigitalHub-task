import { DatePipe } from '@angular/common';
import { Component, DestroyRef, OnInit, inject, input, numberAttribute, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { extractMessage } from '../core/error-message';
import { Booking, Room } from '../core/models';
import { RoomsService } from '../core/rooms.service';
import { hasEnded, isInProgress, toDateInputValue, todayDateInputValue } from '../core/time';
import { BookingForm } from '../booking/booking-form';
import { CancelBookingPanel } from './cancel-booking-panel';

@Component({
  selector: 'app-schedule-page',
  imports: [RouterLink, DatePipe, BookingForm, CancelBookingPanel],
  templateUrl: './schedule-page.html',
  styleUrl: './schedule-page.css',
})
export class SchedulePage implements OnInit {
  private readonly roomsService = inject(RoomsService);
  private readonly destroyRef = inject(DestroyRef);
  private bookingsRequest?: Subscription;

  /** Bound from the `:id` route parameter. */
  readonly id = input.required({ transform: numberAttribute });

  protected readonly room = signal<Room | null>(null);
  protected readonly roomLoading = signal(true);
  protected readonly roomError = signal<string | null>(null);

  protected readonly date = signal(todayDateInputValue());
  protected readonly bookings = signal<Booking[]>([]);
  protected readonly bookingsLoading = signal(false);
  protected readonly bookingsError = signal<string | null>(null);

  protected readonly hasEnded = hasEnded;
  protected readonly isInProgress = isInProgress;

  ngOnInit(): void {
    this.loadRoom();
  }

  protected loadRoom(): void {
    this.roomLoading.set(true);
    this.roomError.set(null);
    this.roomsService
      .getRooms()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (rooms) => {
          const room = rooms.find((r) => r.id === this.id()) ?? null;
          this.room.set(room);
          this.roomLoading.set(false);
          if (room) {
            this.loadBookings();
          } else {
            this.roomError.set(`Room ${this.id()} was not found.`);
          }
        },
        error: (err) => {
          this.roomError.set(extractMessage(err, 'Could not load the room.'));
          this.roomLoading.set(false);
        },
      });
  }

  protected onDateChange(value: string): void {
    if (!value) {
      return;
    }
    this.date.set(value);
    this.loadBookings();
  }

  protected onBooked(booking: Booking): void {
    this.date.set(toDateInputValue(new Date(booking.startTime)));
    this.loadBookings();
  }

  loadBookings(): void {
    this.bookingsRequest?.unsubscribe();
    this.bookingsLoading.set(true);
    this.bookingsError.set(null);
    this.bookingsRequest = this.roomsService
      .getBookings(this.id(), this.date())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (bookings) => {
          this.bookings.set(bookings);
          this.bookingsLoading.set(false);
        },
        error: (err) => {
          this.bookingsError.set(extractMessage(err, 'Could not load bookings.'));
          this.bookingsLoading.set(false);
        },
      });
  }
}
