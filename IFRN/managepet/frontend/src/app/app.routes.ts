import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'login' },
  {
    path: 'login',
    loadComponent: () => import('./features/login/login.component').then((m) => m.LoginComponent),
  },
  {
    path: 'animais',
    canActivate: [authGuard],
    loadComponent: () => import('./shared/layout/layout.component').then((m) => m.LayoutComponent),
    children: [
      {
        path: '',
        pathMatch: 'full',
        loadComponent: () =>
          import('./features/animais/listagem/animais-listagem.component').then(
            (m) => m.AnimaisListagemComponent,
          ),
      },
      {
        path: 'novo',
        loadComponent: () =>
          import('./features/animais/form/animal-form.component').then((m) => m.AnimalFormComponent),
      },
      {
        path: ':id/editar',
        loadComponent: () =>
          import('./features/animais/form/animal-form.component').then((m) => m.AnimalFormComponent),
      },
    ],
  },
  { path: '**', redirectTo: 'login' },
];
