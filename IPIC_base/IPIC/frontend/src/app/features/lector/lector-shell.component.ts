import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { LectorStore } from './lector.store';

// El backend da por caído al lector tras 60 s sin señal: se avisa cada 30 s.
const HEARTBEAT_MS = 30000;

@Component({
  selector: 'app-lector-shell',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  providers: [LectorStore],
  template: `
    <div class="shell admin-shell">
      <aside class="sidebar">
        <div class="brand">
          <div class="brand-logo">IPIC</div>
          <div>
            <div class="brand-title">Control Escolar</div>
            <div class="brand-sub">Lector de acceso</div>
          </div>
        </div>
        <nav class="nav" aria-label="Lector de acceso">
          <a routerLink="escanear" routerLinkActive="active">Escanear QR</a>
        </nav>
        <div class="admin-side-note">Sistema de control de accesos y asistencia escolar</div>
      </aside>

      <div class="content">
        <header class="page-header">
          <div>
            <h1>Lector de acceso</h1>
            <p>Registra la entrada y salida de los alumnos con su código QR</p>
          </div>
          <div class="user-pill">
            <span>{{ auth.fullName() || 'Lector' }}</span>
            <button type="button" class="btn-logout" (click)="auth.logout()">Cerrar sesión</button>
          </div>
        </header>
        <main><router-outlet /></main>
      </div>
    </div>
  `,
})
export class LectorShellComponent implements OnInit, OnDestroy {
  protected readonly auth = inject(AuthService);
  private readonly store = inject(LectorStore);
  private timer?: ReturnType<typeof setInterval>;

  ngOnInit(): void {
    this.store.heartbeat();
    this.timer = setInterval(() => this.store.heartbeat(), HEARTBEAT_MS);
  }

  ngOnDestroy(): void {
    if (this.timer) clearInterval(this.timer);
  }
}
