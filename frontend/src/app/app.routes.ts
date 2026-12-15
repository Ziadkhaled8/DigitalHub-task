import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'rooms' },
  {
    path: 'rooms',
    title: 'Rooms · Room Booking',
    loadComponent: () => import('./rooms/rooms-page').then((m) => m.RoomsPage),
  },
  {
    path: 'rooms/:id',
    title: 'Room schedule · Room Booking',
    loadComponent: () => import('./schedule/schedule-page').then((m) => m.SchedulePage),
  },
  { path: '**', redirectTo: 'rooms' },
];
