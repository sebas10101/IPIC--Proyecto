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
      { path: 'historial', loadComponent: () => import('./features/alumno/historial.component').then(m => m.HistorialComponent) },
      { path: '**', redirectTo: 'inicio' }
    ]
  },
  {
    path: 'administrativo', canActivate: [roleGuard('Administrativo')],
    loadComponent: () => import('./features/staff/staff-panel.component').then(m => m.StaffPanelComponent)
  },
  {
    path: 'directivo', canActivate: [roleGuard('Directivo')],
    loadComponent: () => import('./features/staff/staff-panel.component').then(m => m.StaffPanelComponent)
  },
  {
    path: 'lector', canActivate: [roleGuard('ScannerDevice')],
    loadComponent: () => import('./features/lector/lector-panel.component').then(m => m.LectorPanelComponent)
  },
  { path: '', pathMatch: 'full', redirectTo: 'login' },
  { path: '**', redirectTo: 'login' }
];
