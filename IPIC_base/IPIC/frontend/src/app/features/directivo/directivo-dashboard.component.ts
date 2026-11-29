import { Component, computed, inject } from '@angular/core';
import { LineChartComponent, ChartSeries } from './line-chart.component';
import { INCIDENT_TYPE_LABELS } from './directivo.models';
import { DirectivoStore } from './directivo.store';

@Component({
  selector: 'app-directivo-dashboard',
  standalone: true,
  imports: [LineChartComponent],
  template: `
    @if (store.loading() && !store.dashboard()) {
      <div class="panel empty">Cargando información...</div>
    }

    @if (store.dashboard(); as d) {
      @if (!d.hasData) {
        <div class="panel no-data" role="status">
          <strong>Sin datos disponibles</strong>
          <p>{{ d.message ?? 'No hay datos disponibles para el periodo consultado.' }} Los indicadores se mostrarán cuando existan registros.</p>
        </div>
      }

      <section class="stats dir-kpis">
        <article class="panel stat"><span class="stat-label">Alumnos registrados</span><strong class="stat-value">{{ d.totalActiveStudents }}</strong><span class="stat-hint">Total dentro del sistema</span></article>
        <article class="panel stat"><span class="stat-label">Dentro de la institución</span><strong class="stat-value">{{ d.hasData ? d.insideNow : '—' }}</strong><span class="stat-hint">Alumnos con entrada registrada</span></article>
        <article class="panel stat"><span class="stat-label">Retardos del día</span><strong class="stat-value">{{ d.hasData ? d.lateToday : '—' }}</strong><span class="stat-hint">Entradas fuera de horario</span></article>
        <article class="panel stat"><span class="stat-label">Incidencias activas</span><strong class="stat-value">{{ d.pendingIncidents }}</strong><span class="stat-hint">Casos pendientes de revisión</span></article>
      </section>

      <section class="dir-grid">
        <article class="panel">
          <div class="panel-head"><h2>Resumen por especialidad</h2><span class="panel-note">Comparativo general</span></div>
          @for (s of d.bySpecialty; track s.specialty) {
            <div class="bar-row">
              <div class="bar-label"><span>{{ s.specialty }}</span><strong>{{ s.total }} alumnos</strong></div>
              <div class="bar-track"><div class="bar-fill" [style.width.%]="barWidth(s.total)"></div></div>
              <small class="bar-hint">{{ d.hasData ? 'Presentes hoy: ' + s.present : 'Sin registros hoy' }}</small>
            </div>
          } @empty {
            <p class="empty">No hay alumnos activos registrados.</p>
          }
        </article>

        <article class="panel">
          <div class="panel-head"><h2>Indicadores del día</h2><span class="panel-note">Lectura ejecutiva</span></div>
          <div class="kpi-grid">
            <div class="kpi"><span>Puntualidad</span><strong>{{ pct(store.overview()?.punctualityPercent) }}</strong></div>
            <div class="kpi"><span>Registros completos</span><strong>{{ pct(store.overview()?.completeRecordsPercent) }}</strong></div>
            <div class="kpi"><span>Alumnos fuera</span><strong>{{ d.hasData ? d.exitedToday : '—' }}</strong></div>
            <div class="kpi"><span>Salidas pendientes</span><strong>{{ d.hasData ? d.insideNow : '—' }}</strong></div>
          </div>
        </article>
      </section>

      <section class="panel">
        <div class="panel-head"><h2>Tendencia de entradas, retardos y ausencias</h2><span class="panel-note">Últimos 30 días hábiles</span></div>
        @if (trendHasData()) {
          <app-line-chart title="Tendencia de asistencia" [labels]="trendLabels()" [series]="trendSeries()" />
        } @else {
          <p class="empty">No hay registros en el periodo consultado para graficar.</p>
        }
      </section>

      <section class="panel">
        <div class="panel-head"><h2>Alumnos con atención prioritaria</h2><span class="panel-note">Casos que dirección debería revisar</span></div>
        @if ((store.overview()?.priority ?? []).length) {
          <div class="table-scroll">
            <table class="hist">
              <thead><tr><th>Alumno</th><th>Matrícula</th><th>Especialidad</th><th>Semestre</th><th>Motivo</th><th>Nivel</th></tr></thead>
              <tbody>
                @for (p of store.overview()?.priority; track p.incidentId) {
                  <tr>
                    <td>{{ p.studentName }}</td><td>{{ p.matricula }}</td><td>{{ p.specialty }}</td><td>{{ p.semester }}°</td>
                    <td>{{ typeName(p.type) }}<small class="admin-subline">{{ p.reason }}</small></td>
                    <td><span class="level" [class.level-alta]="p.level === 'Alta'" [class.level-media]="p.level === 'Media'">{{ p.level }}</span></td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        } @else {
          <p class="empty">No hay alumnos con atención prioritaria.</p>
        }
      </section>
    }
  `,
})
export class DirectivoDashboardComponent {
  protected readonly store = inject(DirectivoStore);

  protected readonly trendLabels = computed(() =>
    (this.store.dashboard()?.trend ?? []).map((t) => `${t.date.slice(8, 10)}/${t.date.slice(5, 7)}`)
  );

  protected readonly trendSeries = computed<ChartSeries[]>(() => {
    const trend = this.store.dashboard()?.trend ?? [];
    return [
      { name: 'Entradas', color: '#e0b84a', values: trend.map((t) => t.entries) },
      { name: 'Retardos', color: '#f59e0b', values: trend.map((t) => t.lates) },
      { name: 'Ausencias', color: '#f87171', values: trend.map((t) => t.absences) },
    ];
  });

  // Sin ningún movimiento no se dibuja la gráfica: evita mostrar una línea plana engañosa.
  protected readonly trendHasData = computed(
    () => !!this.store.dashboard()?.hasData && (this.store.dashboard()?.trend ?? []).some((t) => t.entries > 0)
  );

  protected barWidth(total: number): number {
    const max = Math.max(1, ...(this.store.dashboard()?.bySpecialty ?? []).map((s) => s.total));
    return Math.round((total / max) * 100);
  }

  protected pct(value: number | null | undefined): string {
    return value === null || value === undefined ? '—' : `${Math.round(value)}%`;
  }

  protected typeName(type: string): string {
    return INCIDENT_TYPE_LABELS[type] ?? type;
  }
}
