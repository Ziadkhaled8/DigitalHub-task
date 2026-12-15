import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Booking, Room } from './models';

@Injectable({ providedIn: 'root' })
export class RoomsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/rooms`;

  getRooms(): Observable<Room[]> {
    return this.http.get<Room[]>(this.baseUrl);
  }

  /** @param date office day as `yyyy-MM-dd` */
  getBookings(roomId: number, date: string): Observable<Booking[]> {
    const params = new HttpParams().set('date', date);
    return this.http.get<Booking[]>(`${this.baseUrl}/${roomId}/bookings`, { params });
  }

  /** @param start ISO 8601 instant @param end ISO 8601 instant */
  getAvailable(start: string, end: string, minCapacity: number): Observable<Room[]> {
    const params = new HttpParams().set('start', start).set('end', end).set('minCapacity', minCapacity);
    return this.http.get<Room[]>(`${this.baseUrl}/available`, { params });
  }
}
