import { Injectable, signal } from '@angular/core';

/** Holds the app-wide error banner shown for network failures and server errors. */
@Injectable({ providedIn: 'root' })
export class GlobalErrorService {
  private readonly _message = signal<string | null>(null);
  readonly message = this._message.asReadonly();

  show(message: string): void {
    this._message.set(message);
  }

  clear(): void {
    this._message.set(null);
  }
}
