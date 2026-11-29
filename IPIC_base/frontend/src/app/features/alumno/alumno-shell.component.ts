import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { AlumnoStore } from './alumno.store';

@Component({
  selector: 'app-alumno-shell',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  providers: [AlumnoStore],
  template: `
    <div class="shell">
      <aside class="sidebar">
        <div class="brand">
          <div class="brand-logo">IPIC</div>
          <div>
            <div class="brand-title">Control Escolar</div>
            <div class="brand-sub">Perfil Estudiante</div>
          </div>
        </div>

        <nav class="nav" aria-label="Secciones del panel">
          @for (item of nav; track item.path) {
            <a [routerLink]="item.path" routerLinkActive="active">{{ item.label }}</a>
          }
        </nav>
      </aside>

      <div class="content">
        <header class="page-header">
          <div>
            <h1>Panel del Estudiante</h1>
            <p>Consulta personal de entradas, salidas y estado actual</p>
          </div>
          <div class="user-pill">
            <span>{{ auth.fullName() }}</span>
            <button type="button" class="btn-logout" (click)="auth.logout()">Cerrar sesión</button>
          </div>
        </header>

        <main>
          <router-outlet />
        </main>
      </div>
    </div>
  `,
})
export class AlumnoShellComponent implements OnInit, OnDestroy {
  protected readonly auth = inject(AuthService);
  private readonly store = inject(AlumnoStore);

  readonly nav = [
    { path: 'inicio', label: 'Inicio' },
    { path: 'credencial', label: 'Mi credencial' },
    { path: 'historial', label: 'Mi historial' },
    { path: 'datos', label: 'Mis datos' },
  ];

  private timer?: ReturnType<typeof setInterval>;

  ngOnInit(): void {
    this.store.load();
    // Actualización automática: los movimientos nuevos aparecen sin pulsar "Actualizar".
    this.timer = setInterval(() => this.store.load(true), 5000);
  }

  ngOnDestroy(): void {
    if (this.timer) clearInterval(this.timer);
  }
}
