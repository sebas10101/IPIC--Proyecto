import { Component, computed, inject, signal } from '@angular/core';
import { StudentsTableComponent } from './directivo-students-table.component';
import { StudentDayStatus } from './directivo.models';
import { DirectivoStore } from './directivo.store';

@Component({
  selector: 'app-directivo-semestres',
  standalone: true,
  imports: [StudentsTableComponent],
  template: `
    <section class="panel">
      <div class="panel-head"><h2>Vista por semestre</h2><span class="panel-note">Distribución por grado actual</span></div>

      @if (store.overview(); as o) {
        @if (!o.hasData) {
          <div class="no-data" role="status"><strong>Sin registros hoy</strong><p>{{ o.message }}</p></div>
        }
        <div class="semester-grid">
          @for (s of o.bySemester; track s.semester) {
            <article class="semester-card">
              <span>{{ s.semester }}° semestre</span>
              <strong>{{ s.total }}</strong>
              <small>Retardos: {{ o.hasData ? s.lates : '—' }} | Incidencias: {{ s.incidents }}</small>
            </article>
          }
        </div>
      }

      <div class="dir-filters dir-filters-2">
        <select aria-label="Semestre" (change)="semester.set(val($event))">
          <option value="">Todos los semestres</option>
          @for (n of semesters; track n) { <option [value]="n">{{ n }}° semestre</option> }
        </select>
        <input type="search" placeholder="Buscar alumno o matrícula" aria-label="Buscar" (input)="search.set(val($event))" />
      </div>

      <app-students-table [students]="filtered()" />
    </section>
  `,
})
export class DirectivoSemestresComponent {
  protected readonly store = inject(DirectivoStore);
  protected readonly semester = signal('');
  protected readonly search = signal('');
  protected readonly semesters = [1, 2, 3, 4, 5, 6];

  protected readonly filtered = computed<StudentDayStatus[]>(() => {
    const term = this.search().trim().toLowerCase();
    return (this.store.overview()?.students ?? []).filter(
      (s) =>
        (!this.semester() || s.semester === Number(this.semester())) &&
        (!term || s.fullName.toLowerCase().includes(term) || s.matricula.toLowerCase().includes(term))
    );
  });

  protected val(event: Event): string {
    return (event.target as HTMLInputElement | HTMLSelectElement).value;
  }
}
