import { Injectable, inject, signal } from '@angular/core';
import { Observable } from 'rxjs';
import { DirectivoApiService } from './directivo-api.service';
import { AttendanceReport, DashboardData, ExecutiveOverview, IncidentList, ReportFilters } from './directivo.models';
import { errorMessage } from './http-feedback';

// Estado compartido del panel directivo. Se provee en el shell: se destruye al cerrar sesión.
@Injectable()
export class DirectivoStore {
  private readonly api = inject(DirectivoApiService);

  readonly dashboard = signal<DashboardData | null>(null);
  readonly overview = signal<ExecutiveOverview | null>(null);
  readonly incidents = signal<IncidentList | null>(null);
  readonly report = signal<AttendanceReport | null>(null);

  readonly loading = signal(false);
  readonly error = signal('');

  // silent = true: actualización en segundo plano (sin "Cargando..." ni borrar el aviso anterior).
  refreshBoard(silent = false): void {
    this.run(this.api.dashboard(), (v) => this.dashboard.set(v), () => this.dashboard.set(null), silent);
    this.run(this.api.overview(), (v) => this.overview.set(v), () => this.overview.set(null), true);
  }

  loadIncidents(status: string): void {
    this.run(this.api.incidents(status), (v) => this.incidents.set(v), () => this.incidents.set(null));
  }

  loadReport(filters: ReportFilters): void {
    this.run(this.api.attendanceReport(filters), (v) => this.report.set(v), () => this.report.set(null));
  }

  private run<T>(request: Observable<T>, onData: (value: T) => void, onFail: () => void, silent = false): void {
    if (!silent) {
      this.loading.set(true);
      this.error.set('');
    }

    request.subscribe({
      next: (value) => {
        onData(value);
        if (!silent) this.loading.set(false);
        else this.error.set('');
      },
      error: (err: unknown) => {
        // Sin conexión no se muestran cifras viejas que podrían engañar.
        onFail();
        this.error.set(errorMessage(err));
        this.loading.set(false);
      },
    });
  }
}
