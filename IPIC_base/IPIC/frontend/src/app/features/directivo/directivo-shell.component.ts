import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { DirectivoStore } from './directivo.store';

const REFRESH_MS = 15000;

@Component({
  selector: 'app-directivo-shell',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  providers: [DirectivoStore],
  template: `
    <div class="shell admin-shell">
      <aside class="sidebar">
        <div class="brand">
          <div class="brand-logo">IPIC</div>
          <div>
            <div class="brand-title">Control Escolar</div>
            <div class="brand-sub">Perfil Directivo</div>
          </div>
        </div>
        <nav class="nav" aria-label="Secciones del panel directivo">
          @for (item of nav; track item.path) {
            <a [routerLink]="item.path" routerLinkActive="active">{{ item.label }}</a>
          }
        </nav>
        <div class="admin-side-note">Sistema de control de accesos y asistencia escolar</div>
      </aside>

      <div class="content">
        <header class="page-header">
          <div>
            <h1>Panel Directivo</h1>
            <p>Vista general del flujo de entradas y salidas de alumnos</p>
          </div>
          <div class="user-pill">
            <span>{{ auth.fullName() || 'Dirección General' }}</span>
            <button type="button" class="btn-logout" (click)="auth.logout()">Cerrar sesión</button>
          </div>
        </header>

        @if (store.error()) {
          <div class="notice" role="alert">{{ store.error() }}</div>
        }
        <main><router-outlet /></main>
      </div>
    </div>
  `,
})
export class DirectivoShellComponent implements OnInit, OnDestroy {
  protected readonly auth = inject(AuthService);
  protected readonly store = inject(DirectivoStore);
  private timer?: ReturnType<typeof setInterval>;

  readonly nav = [
    { path: 'inicio', label: 'Dashboard' },
    { path: 'especialidades', label: 'Especialidades' },
    { path: 'semestres', label: 'Semestres' },
    { path: 'alertas', label: 'Alertas críticas' },
    { path: 'reportes', label: 'Reportes' },
  ];

  ngOnInit(): void {
    this.store.refreshBoard();
    // Indicadores siempre actualizados: se consultan de nuevo cada pocos segundos.
    this.timer = setInterval(() => this.store.refreshBoard(true), REFRESH_MS);
  }

  ngOnDestroy(): void {
    if (this.timer) clearInterval(this.timer);
  }
}
