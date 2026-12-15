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
  {
    path: 'availability',
    title: 'Find a free room · Room Booking',
    loadComponent: () => import('./availability/availability-page').then((m) => m.AvailabilityPage),
  },
  { path: '**', redirectTo: 'rooms' },
];
