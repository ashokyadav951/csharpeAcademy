import { Routes } from '@angular/router';
import { learnerAccessGuard } from './core/Guards/learner-access.guard';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./Pages/dashboard/dashboard.component').then((m) => m.DashboardComponent),
  },
  {
    path: 'tutorials',
    canActivate: [learnerAccessGuard],
    loadComponent: () =>
      import('./Pages/tutorials/tutorials.component').then((m) => m.TutorialsComponent),
  },
  {
    path: 'tutorials/:slug',
    canActivate: [learnerAccessGuard],
    loadComponent: () =>
      import('./Pages/tutorials/tutorials.component').then((m) => m.TutorialsComponent),
  },
  {
    path: 'playground',
    canActivate: [learnerAccessGuard],
    loadComponent: () =>
      import('./Pages/code-playground/code-playground.component').then((m) => m.CodePlaygroundComponent),
  },
  {
    path: 'exercises',
    canActivate: [learnerAccessGuard],
    loadComponent: () =>
      import('./Pages/exercises/exercises.component').then((m) => m.ExercisesComponent),
  },
  {
    path: 'quizzes',
    canActivate: [learnerAccessGuard],
    loadComponent: () =>
      import('./Pages/quizzes/quizzes.component').then((m) => m.QuizzesComponent),
  },
  {
    path: 'progress',
    canActivate: [learnerAccessGuard],
    loadComponent: () =>
      import('./Pages/progress/progress.component').then((m) => m.ProgressComponent),
  },
  { path: '**', redirectTo: '' },
];
