import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { AdminStore } from './admin.store';

@Component({
  selector: 'app-admin-shell', standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  providers: [AdminStore],
  template: `
    <div class="shell admin-shell">
      <aside class="sidebar">
        <div class="brand"><div class="brand-logo">IPIC</div><div><div class="brand-title">Control Escolar</div><div class="brand-sub">Panel Administrativo</div></div></div>
        <nav class="nav" aria-label="Secciones administrativas">
          @for (item of nav; track item.path) { <a [routerLink]="item.path" routerLinkActive="active">{{ item.label }}</a> }
        </nav>
        <div class="admin-side-note">Sistema de control de accesos y asistencia escolar</div>
      </aside>
      <div class="content">
        <header class="page-header">
          <div><h1>Panel Administrativo</h1><p>Gestión y seguimiento de la asistencia institucional</p></div>
          <div class="user-pill"><span>{{ auth.fullName() || 'Administrativo' }}</span><button type="button" class="btn-logout" (click)="auth.logout()">Cerrar sesión</button></div>
        </header>
        <main><router-outlet /></main>
      </div>
    </div>
  `
})
export class AdminShellComponent {
  protected readonly auth = inject(AuthService);
  readonly nav = [
    { path: 'inicio', label: '▦  Resumen general' },
    { path: 'alumnos', label: '♙  Alumnos' },
    { path: 'incidencias', label: '⚑  Incidencias' },
    { path: 'movimientos', label: '⇄  Movimientos' },
    { path: 'registro-manual', label: '＋  Registro manual' }
  ];
}
