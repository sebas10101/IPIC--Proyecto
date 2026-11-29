import { Routes } from '@angular/router';
import { roleGuard } from './core/auth.guard';

export const routes: Routes = [
  { path: 'login', loadComponent: () => import('./features/auth/login.component').then(m => m.LoginComponent) },
  {
    path: 'alumno', canActivate: [roleGuard('Alumno')],
    loadComponent: () => import('./features/alumno/alumno-shell.component').then(m => m.AlumnoShellComponent),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'inicio' },
      { path: 'inicio', loadComponent: () => import('./features/alumno/inicio.component').then(m => m.InicioComponent) },
      { path: 'credencial', loadComponent: () => import('./features/alumno/credencial.component').then(m => m.CredencialComponent) },
      { path: 'historial', loadComponent: () => import('./features/alumno/historial.component').then(m => m.HistorialComponent) },
      { path: 'datos', loadComponent: () => import('./features/alumno/datos.component').then(m => m.DatosComponent) },
      { path: '**', redirectTo: 'inicio' }
    ]
  },
  {
    path: 'administrativo',
    canActivate: [roleGuard('Administrativo')],
    loadComponent: () => import('./features/administrativo/admin-shell.component').then(m => m.AdminShellComponent),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'inicio' },
      { path: 'inicio', loadComponent: () => import('./features/administrativo/admin-page.component').then(m => m.AdminPageComponent) },
      { path: 'alumnos', loadComponent: () => import('./features/administrativo/admin-page.component').then(m => m.AdminPageComponent) },
      { path: 'incidencias', loadComponent: () => import('./features/administrativo/admin-page.component').then(m => m.AdminPageComponent) },
      { path: 'movimientos', loadComponent: () => import('./features/administrativo/admin-page.component').then(m => m.AdminPageComponent) },
      { path: 'registro-manual', loadComponent: () => import('./features/administrativo/admin-page.component').then(m => m.AdminPageComponent) },
      { path: '**', redirectTo: 'inicio' }
    ]
  },
  {
    path: 'directivo',
    canActivate: [roleGuard('Directivo')],
    loadComponent: () => import('./features/directivo/directivo-shell.component').then(m => m.DirectivoShellComponent),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'inicio' },
      { path: 'inicio', loadComponent: () => import('./features/directivo/directivo-dashboard.component').then(m => m.DirectivoDashboardComponent) },
      { path: 'especialidades', loadComponent: () => import('./features/directivo/directivo-especialidades.component').then(m => m.DirectivoEspecialidadesComponent) },
      { path: 'semestres', loadComponent: () => import('./features/directivo/directivo-semestres.component').then(m => m.DirectivoSemestresComponent) },
      { path: 'alertas', loadComponent: () => import('./features/directivo/directivo-alertas.component').then(m => m.DirectivoAlertasComponent) },
      { path: 'reportes', loadComponent: () => import('./features/directivo/directivo-reportes.component').then(m => m.DirectivoReportesComponent) },
      { path: '**', redirectTo: 'inicio' }
    ]
  },
  {
    path: 'lector',
    canActivate: [roleGuard('ScannerDevice')],
    loadComponent: () => import('./features/lector/lector-shell.component').then(m => m.LectorShellComponent),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'escanear' },
      { path: 'escanear', loadComponent: () => import('./features/lector/lector-page.component').then(m => m.LectorPageComponent) },
      { path: '**', redirectTo: 'escanear' }
    ]
  },
  { path: '', pathMatch: 'full', redirectTo: 'login' },
  { path: '**', redirectTo: 'login' }
];
