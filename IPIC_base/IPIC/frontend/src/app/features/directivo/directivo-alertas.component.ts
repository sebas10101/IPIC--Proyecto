import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { INCIDENT_TYPE_LABELS, Incident } from './directivo.models';
import { DirectivoStore } from './directivo.store';

@Component({
  selector: 'app-directivo-alertas',
  standalone: true,
  template: `
    <section class="panel">
      <div class="panel-head">
        <div><h2>Alertas críticas</h2><p class="panel-note">Incidencias pendientes que requieren atención de dirección.</p></div>
        <select aria-label="Nivel" (change)="onlyCritical.set(level($event) === 'critical')">
          <option value="critical">Solo críticas (nivel Alta)</option>
          <option value="all">Todas las pendientes</option>
        </select>
      </div>

      @if (store.loading() && !store.incidents()) {
        <p class="empty">Cargando información...</p>
      } @else if (store.incidents(); as list) {
        @if (visible().length === 0) {
          <div class="no-data" role="status">
            <strong>{{ onlyCritical() ? 'Sin alertas críticas' : 'Sin incidencias pendientes' }}</strong>
            <p>{{ list.message ?? 'No hay casos que mostrar con el filtro seleccionado.' }}</p>
          </div>
        } @else {
          <div class="table-scroll">
            <table class="hist">
              <thead><tr><th>Alumno</th><th>Especialidad</th><th>Tipo</th><th>Fecha</th><th>Descripción</th><th>Nivel</th></tr></thead>
              <tbody>
                @for (i of visible(); track i.id) {
                  <tr>
                    <td>{{ i.studentName }}<small class="admin-subline">{{ i.matricula }} · {{ i.semester }}° semestre</small></td>
                    <td>{{ i.specialty }}</td>
                    <td>{{ typeName(i.type) }}</td>
                    <td>{{ i.date }}</td>
                    <td>{{ i.description }}</td>
                    <td><span class="level" [class.level-alta]="i.severity === 'Alta'" [class.level-media]="i.severity === 'Media'">{{ i.severity }}</span></td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
          <p class="panel-foot">Resultados: {{ visible().length }}</p>
        }
      }
    </section>
  `,
})
export class DirectivoAlertasComponent implements OnInit {
  protected readonly store = inject(DirectivoStore);
  protected readonly onlyCritical = signal(true);

  protected readonly visible = computed<Incident[]>(() => {
    const items = this.store.incidents()?.items ?? [];
    return this.onlyCritical() ? items.filter((i) => i.severity === 'Alta') : items;
  });

  ngOnInit(): void {
    this.store.loadIncidents('Pendiente');
  }

  protected level(event: Event): string {
    return (event.target as HTMLSelectElement).value;
  }

  protected typeName(type: string): string {
    return INCIDENT_TYPE_LABELS[type] ?? type;
  }
}
