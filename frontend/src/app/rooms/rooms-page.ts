import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { extractMessage } from '../core/error-message';
import { Room } from '../core/models';
import { RoomsService } from '../core/rooms.service';

@Component({
  selector: 'app-rooms-page',
  imports: [RouterLink],
  templateUrl: './rooms-page.html',
  styleUrl: './rooms-page.css',
})
export class RoomsPage implements OnInit {
  private readonly roomsService = inject(RoomsService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly rooms = signal<Room[]>([]);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.load();
  }

  protected load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.roomsService
      .getRooms()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (rooms) => {
          this.rooms.set(rooms);
          this.loading.set(false);
        },
        error: (err) => {
          this.error.set(extractMessage(err, 'Could not load rooms.'));
          this.loading.set(false);
        },
      });
  }
}
