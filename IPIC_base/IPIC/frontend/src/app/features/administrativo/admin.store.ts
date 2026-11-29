import { Injectable, inject, signal } from '@angular/core';
import { AdminApiService } from './admin-api.service';

@Injectable()
export class AdminStore {
  private readonly api = inject(AdminApiService);
  readonly dashboard = signal<any>(null);
  readonly students = signal<any[]>([]);
  readonly studentPage = signal<any>(null);
  readonly filters = signal<any>({ specialties: [], semesters: [], statuses: [] });
  readonly incidents = signal<any[]>([]);
  readonly movements = signal<any[]>([]);
  readonly loading = signal(false);
  readonly error = signal('');
  readonly message = signal('');

  // silent = true: actualización en segundo plano (sin "Cargando..." ni mensajes de error).
  private run<T>(request: import('rxjs').Observable<T>, success: (value: T) => void, silent = false): void {
    if (!silent) { this.loading.set(true); this.error.set(''); this.message.set(''); }
    request.subscribe({
      next: value => { success(value); if (!silent) this.loading.set(false); },
      error: err => {
        if (silent) return;
        this.error.set(err?.error?.message || 'No fue posible consultar la información. Verifica la conexión con el servidor.');
        this.loading.set(false);
      }
    });
  }
  loadDashboard(silent = false): void { this.run(this.api.dashboard(), v => this.dashboard.set(v), silent); }
  loadFilters(): void { this.run(this.api.studentFilters(), v => this.filters.set(v)); }
  searchStudents(search = '', specialty = '', semester = '', status = '', silent = false): void {
    this.run(this.api.students({ search, specialty, semester: semester ? Number(semester) : null, status, page: 1, pageSize: 50 }),
      (v: any) => { this.studentPage.set(v); this.students.set(v?.items ?? []); }, silent);
  }
  loadIncidents(status = '', silent = false): void {
    this.run(this.api.incidents(status), (v: any) => this.incidents.set(v?.items ?? []), silent);
  }
  loadMovements(date = '', silent = false): void {
    this.run(this.api.movements(date), (v: any) => this.movements.set(Array.isArray(v) ? v : v?.items ?? []), silent);
  }
  resolve(id: string, note: string): void {
    this.run(this.api.resolveIncident(id, note), () => { this.message.set('La incidencia se marcó como atendida.'); this.loadIncidents(); });
  }
  register(body: { matricula: string; type: string; reason: string }): void {
    this.run(this.api.manualAttendance(body), () => this.message.set('El movimiento se registró correctamente.'));
  }
}
