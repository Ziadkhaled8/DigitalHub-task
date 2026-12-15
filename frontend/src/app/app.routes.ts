import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'rooms' },
  {
    path: 'rooms',
    title: 'Rooms · Room Booking',
    loadComponent: () => import('./rooms/rooms-page').then((m) => m.RoomsPage),
  },
  { path: '**', redirectTo: 'rooms' },
];
