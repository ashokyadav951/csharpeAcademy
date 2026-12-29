import { Routes } from '@angular/router';
import { learnerAccessGuard } from './core/Guards/learner-access.guard';

const csharpFeatureRoutes: Routes = [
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
  {
    path: 'challenges',
    canActivate: [learnerAccessGuard],
    loadComponent: () =>
      import('./Pages/challenges/challenges.component').then((m) => m.ChallengesComponent),
  },
  {
    path: 'examples',
    canActivate: [learnerAccessGuard],
    loadComponent: () =>
      import('./Pages/examples/examples.component').then((m) => m.ExamplesComponent),
  },
  {
    path: 'certificate',
    canActivate: [learnerAccessGuard],
    loadComponent: () =>
      import('./Pages/certificate/certificate.component').then((m) => m.CertificateComponent),
  },
  {
    path: 'study-plan',
    canActivate: [learnerAccessGuard],
    loadComponent: () =>
      import('./Pages/study-plan/study-plan.component').then((m) => m.StudyPlanComponent),
  },
  {
    path: 'syllabus',
    canActivate: [learnerAccessGuard],
    loadComponent: () =>
      import('./Pages/syllabus/syllabus.component').then((m) => m.SyllabusComponent),
  },
  {
    path: 'exam-prep',
    canActivate: [learnerAccessGuard],
    loadComponent: () =>
      import('./Pages/exam-prep/exam-prep.component').then((m) => m.ExamPrepComponent),
  },
];

export const routes: Routes = [
  // Unified root & preserved C# routes
  ...csharpFeatureRoutes,

  // Namespaced C# track routes (/learn/csharp/...)
  {
    path: 'learn/csharp',
    children: csharpFeatureRoutes,
  },

  // Namespaced JavaScript track routes (/learn/javascript/...)
  {
    path: 'learn/javascript',
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./features/javascript/pages/js-dashboard/js-dashboard.component').then(
            (m) => m.JsDashboardComponent
          ),
      },
      {
        path: 'tutorials',
        redirectTo: 'tutorials/what-is-javascript',
        pathMatch: 'full',
      },
      {
        path: 'tutorials/:slug',
        loadComponent: () =>
          import('./features/javascript/pages/js-tutorials/js-tutorials.component').then(
            (m) => m.JsTutorialsComponent
          ),
      },
      {
        path: 'playground',
        loadComponent: () =>
          import('./features/javascript/pages/js-playground/js-playground.component').then(
            (m) => m.JsPlaygroundComponent
          ),
      },
      {
        path: 'exercises',
        loadComponent: () =>
          import('./features/javascript/pages/js-exercises/js-exercises.component').then(
            (m) => m.JsExercisesComponent
          ),
      },
      {
        path: 'quizzes',
        loadComponent: () =>
          import('./features/javascript/pages/js-quizzes/js-quizzes.component').then(
            (m) => m.JsQuizzesComponent
          ),
      },
      {
        path: 'projects',
        loadComponent: () =>
          import('./features/javascript/pages/js-projects/js-projects.component').then(
            (m) => m.JsProjectsComponent
          ),
      },
      {
        path: 'roadmap',
        loadComponent: () =>
          import('./features/javascript/pages/js-roadmap/js-roadmap.component').then(
            (m) => m.JsRoadmapComponent
          ),
      },
      {
        path: 'progress',
        loadComponent: () =>
          import('./features/javascript/pages/js-progress/js-progress.component').then(
            (m) => m.JsProgressComponent
          ),
      },
    ],
  },

  { path: '**', redirectTo: '' },
];
