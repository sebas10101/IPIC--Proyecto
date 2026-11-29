import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { AuthService } from '../../core/auth.service';
import { ReaderStatus } from '../../core/models';
import { PanelApiService } from '../../core/panel-api.service';

// El backend da por caído al lector tras 60 s sin señal: se avisa cada 30 s.
const HEARTBEAT_MS = 30000;

// Lector de la puerta (historia 02, escenario 5): solo informa que está conectado.
@Component({
  selector: 'app-lector-panel',
  standalone: true,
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
          <a class="active">Estado del lector</a>
        </nav>
        <div class="admin-side-note">Sistema de control de accesos y asistencia escolar</div>
      </aside>

      <div class="content">
        <header class="page-header">
          <div>
            <h1>Lector de acceso</h1>
            <p>Envía su señal de vida para que el sistema sepa que está disponible</p>
          </div>
          <div class="user-pill">
            <span>{{ auth.fullName() || 'Lector' }}</span>
            <button type="button" class="btn-logout" (click)="auth.logout()">Cerrar sesión</button>
          </div>
        </header>

        <main>
          <section class="panel">
            <div class="panel-head"><h2>Estado del lector</h2></div>
            <div class="reader-state">
              <span class="reader-dot" [class.reader-dot-off]="!connected()"></span>
              <span>{{ message() }}</span>
            </div>
          </section>
        </main>
      </div>
    </div>
  `,
})
export class LectorPanelComponent implements OnInit, OnDestroy {
  protected readonly auth = inject(AuthService);
  private readonly api = inject(PanelApiService);
  private timer?: ReturnType<typeof setInterval>;

  readonly connected = signal(false);
  readonly message = signal('Conectando con el servidor...');

  ngOnInit(): void {
    this.heartbeat();
    this.timer = setInterval(() => this.heartbeat(), HEARTBEAT_MS);
  }

  ngOnDestroy(): void {
    if (this.timer) clearInterval(this.timer);
  }

  private heartbeat(): void {
    this.api.heartbeat().subscribe({
      next: (status: ReaderStatus) => {
        this.connected.set(status.connected);
        this.message.set(status.message);
      },
      error: () => {
        this.connected.set(false);
        this.message.set('Sin conexión con el servidor. Reintentando...');
      },
    });
  }
}
