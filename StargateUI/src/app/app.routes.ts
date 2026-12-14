import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'people' },
  {
    path: 'people',
    loadComponent: () =>
      import('./features/people/people-list/people-list').then(m => m.PeopleList),
  },
  { path: '**', redirectTo: 'people' },
];
