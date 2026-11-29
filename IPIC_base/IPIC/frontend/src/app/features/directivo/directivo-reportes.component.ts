import { Component, computed, inject, signal } from '@angular/core';
import { DirectivoApiService } from './directivo-api.service';
import { ExportFormat, ReportFilters } from './directivo.models';
import { DirectivoStore } from './directivo.store';
import { blobErrorMessage, downloadBlob } from './http-feedback';
import { ChartSeries, LineChartComponent } from './line-chart.component';

@Component({
  selector: 'app-directivo-reportes',
  standalone: true,
  imports: [LineChartComponent],
  template: `
    <section class="panel">
      <div class="panel-head"><div><h2>Reportes de asistencia</h2><p class="panel-note">Sin fechas se consultan los últimos 30 días.</p></div></div>

      <div class="dir-filters dir-filters-report">
        <label>Desde<input type="date" aria-label="Desde" (change)="setFilter('from', $event)" /></label>
        <label>Hasta<input type="date" aria-label="Hasta" (change)="setFilter('to', $event)" /></label>
        <label>Especialidad
          <select aria-label="Especialidad" (change)="setFilter('specialty', $event)">
            <option value="">Todas</option><option value="Computación">Computación</option><option value="Ejecutivo Bilingüe">Ejecutivo Bilingüe</option>
          </select>
        </label>
        <label>Semestre
          <select aria-label="Semestre" (change)="setFilter('semester', $event)">
            <option value="">Todos</option>
            @for (n of semesters; track n) { <option [value]="n">{{ n }}°</option> }
          </select>
        </label>
        <button type="button" class="btn-gold" [disabled]="store.loading()" (click)="generate()">Generar</button>
      </div>
    </section>

    @if (store.loading()) { <div class="panel empty">Generando reporte...</div> }
    @if (exportError()) { <div class="notice" role="alert">{{ exportError() }}</div> }

    @if (store.report(); as r) {
      @if (!hasData()) {
        <div class="panel no-data" role="status">
          <strong>Sin datos disponibles</strong>
          <p>{{ r.message ?? 'No hay datos de asistencia en el periodo consultado.' }}</p>
        </div>
      } @else {
        <section class="stats dir-kpis">
          <article class="panel stat"><span class="stat-label">Asistencia</span><strong class="stat-value">{{ r.summary.attendancePercent }}%</strong><span class="stat-hint">{{ r.from }} al {{ r.to }}</span></article>
          <article class="panel stat"><span class="stat-label">Retardos</span><strong class="stat-value">{{ r.summary.lates }}</strong><span class="stat-hint">Días con entrada tardía</span></article>
          <article class="panel stat"><span class="stat-label">Ausencias</span><strong class="stat-value">{{ r.summary.absences }}</strong><span class="stat-hint">Días sin registro</span></article>
          <article class="panel stat"><span class="stat-label">Días escolares</span><strong class="stat-value">{{ r.summary.schoolDays }}</strong><span class="stat-hint">{{ r.summary.totalStudents }} alumnos activos</span></article>
        </section>

        <section class="panel">
          <div class="panel-head">
            <h2>Exportar reporte</h2>
            <div class="admin-inline">
              <button type="button" class="btn-gold" [disabled]="exporting() !== null" (click)="exportAs('pdf')">{{ exporting() === 'pdf' ? 'Generando...' : 'Exportar PDF' }}</button>
              <button type="button" class="btn-gold" [disabled]="exporting() !== null" (click)="exportAs('xlsx')">{{ exporting() === 'xlsx' ? 'Generando...' : 'Exportar Excel' }}</button>
            </div>
          </div>
          <p class="panel-note">El reporte solo puede descargarse en formato PDF o Excel.</p>
        </section>

        <section class="panel">
          <div class="panel-head"><h2>Asistencia diaria</h2><span class="panel-note">Presentes, retardos y ausencias</span></div>
          <app-line-chart title="Asistencia diaria" [labels]="dailyLabels()" [series]="dailySeries()" />
        </section>

        <section class="dir-grid">
          <article class="panel">
            <div class="panel-head"><h2>Por especialidad</h2></div>
            <div class="table-scroll"><table class="hist">
              <thead><tr><th>Especialidad</th><th>Alumnos</th><th>Retardos</th><th>Ausencias</th><th>% Asist.</th></tr></thead>
              <tbody>@for (g of r.bySpecialty; track g.label) { <tr><td>{{ g.label }}</td><td>{{ g.students }}</td><td>{{ g.lates }}</td><td>{{ g.absences }}</td><td>{{ g.attendancePercent }}%</td></tr> }</tbody>
            </table></div>
          </article>
          <article class="panel">
            <div class="panel-head"><h2>Por semestre</h2></div>
            <div class="table-scroll"><table class="hist">
              <thead><tr><th>Semestre</th><th>Alumnos</th><th>Retardos</th><th>Ausencias</th><th>% Asist.</th></tr></thead>
              <tbody>@for (g of r.bySemester; track g.label) { <tr><td>{{ g.label }}</td><td>{{ g.students }}</td><td>{{ g.lates }}</td><td>{{ g.absences }}</td><td>{{ g.attendancePercent }}%</td></tr> }</tbody>
            </table></div>
          </article>
        </section>

        <section class="panel">
          <div class="panel-head"><h2>Detalle por alumno</h2></div>
          <div class="table-scroll"><table class="hist">
            <thead><tr><th>Matrícula</th><th>Alumno</th><th>Especialidad</th><th>Sem.</th><th>Asistencias</th><th>Retardos</th><th>Ausencias</th><th>% Asist.</th></tr></thead>
            <tbody>@for (s of r.students; track s.matricula) { <tr><td>{{ s.matricula }}</td><td>{{ s.studentName }}</td><td>{{ s.specialty }}</td><td>{{ s.semester }}</td><td>{{ s.daysPresent }}</td><td>{{ s.lates }}</td><td>{{ s.absences }}</td><td>{{ s.attendancePercent }}%</td></tr> }</tbody>
          </table></div>
        </section>
      }
    }
  `,
})
export class DirectivoReportesComponent {
  protected readonly store = inject(DirectivoStore);
  private readonly api = inject(DirectivoApiService);

  protected readonly semesters = [1, 2, 3, 4, 5, 6];
  protected readonly exporting = signal<ExportFormat | null>(null);
  protected readonly exportError = signal('');

  private filters: ReportFilters = { from: '', to: '', specialty: '', semester: '' };
  // Filtros con los que se generó el reporte en pantalla: la exportación siempre coincide con lo que se ve.
  private generated: ReportFilters = { ...this.filters };

  protected readonly hasData = computed(() => {
    const r = this.store.report();
    return !!r && r.summary.schoolDays > 0 && r.students.length > 0;
  });

  protected readonly dailyLabels = computed(() =>
    (this.store.report()?.daily ?? []).map((d) => `${d.date.slice(8, 10)}/${d.date.slice(5, 7)}`)
  );

  protected readonly dailySeries = computed<ChartSeries[]>(() => {
    const daily = this.store.report()?.daily ?? [];
    return [
      { name: 'Presentes', color: '#e0b84a', values: daily.map((d) => d.present) },
      { name: 'Retardos', color: '#f59e0b', values: daily.map((d) => d.lates) },
      { name: 'Ausencias', color: '#f87171', values: daily.map((d) => d.absences) },
    ];
  });

  protected setFilter(key: keyof ReportFilters, event: Event): void {
    this.filters = { ...this.filters, [key]: (event.target as HTMLInputElement | HTMLSelectElement).value };
  }

  protected generate(): void {
    this.exportError.set('');
    this.generated = { ...this.filters };
    this.store.loadReport(this.generated);
  }

  protected exportAs(format: ExportFormat): void {
    const report = this.store.report();
    if (!report || !this.hasData()) return;

    this.exportError.set('');
    this.exporting.set(format);

    this.api.exportReport(format, this.generated).subscribe({
      next: (blob) => {
        downloadBlob(blob, `reporte-asistencia_${report.from}_${report.to}.${format}`);
        this.exporting.set(null);
      },
      error: (err: unknown) => {
        this.exporting.set(null);
        void blobErrorMessage(err).then((message) => this.exportError.set(message));
      },
    });
  }
}
