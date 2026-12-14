import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'people' },
  {
    path: 'people',
    title: 'People · Stargate',
    loadComponent: () =>
      import('./features/people/people-list/people-list').then(m => m.PeopleList),
  },
  {
    path: 'people/:name',
    title: route => `${route.paramMap.get('name')} · Stargate`,
    loadComponent: () =>
      import('./features/people/person-detail/person-detail').then(m => m.PersonDetail),
  },
  { path: '**', redirectTo: 'people' },
];
