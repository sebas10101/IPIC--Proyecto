import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { AuthService } from '../../core/auth.service';
import { DashboardData } from '../../core/models';
import { PanelApiService } from '../../core/panel-api.service';

const REFRESH_MS = 15000;

// Panel de Administrativo y Directivo (historia 03). Ambos ven los indicadores generales;
// el administrativo además tiene herramientas de gestión.
@Component({
  selector: 'app-staff-panel',
  standalone: true,
  template: `
    <div class="shell admin-shell">
      <aside class="sidebar">
        <div class="brand">
          <div class="brand-logo">IPIC</div>
          <div>
            <div class="brand-title">Control Escolar</div>
            <div class="brand-sub">{{ esAdmin() ? 'Panel Administrativo' : 'Perfil Directivo' }}</div>
          </div>
        </div>
        <nav class="nav" aria-label="Secciones del panel">
          <a class="active">Resumen general</a>
        </nav>
        <div class="admin-side-note">Sistema de control de accesos y asistencia escolar</div>
      </aside>

      <div class="content">
        <header class="page-header">
          <div>
            <h1>{{ esAdmin() ? 'Panel Administrativo' : 'Panel Directivo' }}</h1>
            <p>
              {{ esAdmin()
                ? 'Herramientas de gestión y consulta de la asistencia institucional'
                : 'Indicadores generales del flujo de entradas y salidas' }}
            </p>
          </div>
          <div class="user-pill">
            <span>{{ auth.fullName() }}</span>
            <button type="button" class="btn-logout" (click)="auth.logout()">Cerrar sesión</button>
          </div>
        </header>

        @if (error()) {
          <div class="notice" role="alert">{{ error() }}</div>
        }

        <main>
          @if (loading() && !data()) {
            <div class="panel empty">Cargando información...</div>
          }

          @if (data(); as d) {
            @if (!d.hasData) {
              <div class="panel no-data" role="status">
                <strong>Sin datos disponibles</strong>
                <p>{{ d.message ?? 'No hay datos disponibles para el periodo consultado.' }}</p>
              </div>
            }

            <section class="stats">
              <article class="panel stat">
                <span class="stat-label">Alumnos activos</span>
                <strong class="stat-value">{{ d.totalActiveStudents }}</strong>
                <span class="stat-hint">Total dentro del sistema</span>
              </article>
              <article class="panel stat">
                <span class="stat-label">Dentro de la institución</span>
                <strong class="stat-value">{{ d.hasData ? d.insideNow : '—' }}</strong>
                <span class="stat-hint">Alumnos con entrada registrada</span>
              </article>
              <article class="panel stat">
                <span class="stat-label">Retardos del día</span>
                <strong class="stat-value">{{ d.hasData ? d.lateToday : '—' }}</strong>
                <span class="stat-hint">Entradas fuera de horario</span>
              </article>
              <article class="panel stat">
                <span class="stat-label">Presentes hoy</span>
                <strong class="stat-value">{{ d.hasData ? d.presentToday : '—' }}</strong>
                <span class="stat-hint">Alumnos con algún registro hoy</span>
              </article>
            </section>

            <section class="panel">
              <div class="panel-head"><h2>Resumen por especialidad</h2></div>
              @for (s of d.bySpecialty; track s.specialty) {
                <div class="bar-row">
                  <div class="bar-label"><span>{{ s.specialty }}</span><strong>{{ s.total }} alumnos</strong></div>
                  <div class="bar-track"><div class="bar-fill" [style.width.%]="barWidth(s.total)"></div></div>
                  <small class="bar-hint">{{ d.hasData ? 'Presentes hoy: ' + s.present : 'Sin registros hoy' }}</small>
                </div>
              } @empty {
                <p class="empty">No hay alumnos activos registrados.</p>
              }
            </section>

            <section class="panel">
              <div class="panel-head"><h2>Lector de credenciales</h2></div>
              <div class="reader-state">
                <span class="reader-dot" [class.reader-dot-off]="!d.reader.connected"></span>
                <span>{{ d.reader.message }}</span>
              </div>
            </section>
          }

          @if (esAdmin()) {
            <section class="panel">
              <div class="panel-head"><h2>Herramientas de gestión</h2></div>
              <p class="muted">
                Simula la caída de la base de datos para comprobar que el inicio de sesión no permite el acceso
                (solo en desarrollo). Mientras esté caída, los paneles no muestran datos.
              </p>
              <button type="button" class="btn-ghost" (click)="toggleOutage()" [disabled]="toolBusy()">
                {{ outage() ? 'Restablecer base de datos' : 'Simular caída de la base de datos' }}
              </button>
              @if (toolMessage()) {
                <div class="admin-success" role="status">{{ toolMessage() }}</div>
              }
            </section>
          }
        </main>
      </div>
    </div>
  `,
})
export class StaffPanelComponent implements OnInit, OnDestroy {
  protected readonly auth = inject(AuthService);
  private readonly api = inject(PanelApiService);

  readonly esAdmin = computed(() => this.auth.role()?.trim().toLocaleLowerCase() === 'administrativo');

  readonly data = signal<DashboardData | null>(null);
  readonly loading = signal(false);
  readonly error = signal('');

  readonly outage = signal(false);
  readonly toolBusy = signal(false);
  readonly toolMessage = signal('');

  private timer?: ReturnType<typeof setInterval>;

  ngOnInit(): void {
    this.load();
    // Indicadores siempre actualizados: se consultan de nuevo cada pocos segundos.
    this.timer = setInterval(() => this.load(true), REFRESH_MS);
  }

  ngOnDestroy(): void {
    if (this.timer) clearInterval(this.timer);
  }

  barWidth(total: number): number {
    const max = Math.max(1, ...(this.data()?.bySpecialty.map((s) => s.total) ?? [1]));
    return Math.round((total / max) * 100);
  }

  // silent = true: actualización en segundo plano (sin "Cargando...").
  load(silent = false): void {
    if (!silent) {
      this.loading.set(true);
      this.error.set('');
    }

    this.api.staffDashboard().subscribe({
      next: (value) => {
        this.data.set(value);
        this.error.set('');
        this.loading.set(false);
      },
      error: (err: HttpErrorResponse) => {
        // Sin conexión no se muestran cifras viejas que podrían engañar.
        this.data.set(null);
        this.loading.set(false);
        this.error.set(this.messageFor(err));
      },
    });
  }

  toggleOutage(): void {
    this.toolBusy.set(true);
    this.toolMessage.set('');
    const down = !this.outage();

    this.api.simulateDatabaseOutage(down).subscribe({
      next: () => {
        this.outage.set(down);
        this.toolBusy.set(false);
        this.toolMessage.set(down ? 'Base de datos caída (simulación).' : 'Base de datos restablecida.');
        this.load(true);
      },
      error: (err: HttpErrorResponse) => {
        this.toolBusy.set(false);
        this.error.set(err.error?.message ?? 'No fue posible cambiar el estado de la base de datos.');
      },
    });
  }

  private messageFor(err: HttpErrorResponse): string {
    if (err.status === 0 || err.status === 503) {
      return 'No hay conexión con el servidor o con la base de datos institucional. No se muestran datos; intenta de nuevo.';
    }
    return err.error?.message ?? 'No fue posible consultar la información. Intenta de nuevo.';
  }
}
