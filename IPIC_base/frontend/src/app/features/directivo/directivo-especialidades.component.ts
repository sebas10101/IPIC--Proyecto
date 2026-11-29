import { Component, computed, inject, signal } from '@angular/core';
import { StudentsTableComponent } from './directivo-students-table.component';
import { STATE_LABELS, StudentDayStatus } from './directivo.models';
import { DirectivoStore } from './directivo.store';

@Component({
  selector: 'app-directivo-especialidades',
  standalone: true,
  imports: [StudentsTableComponent],
  template: `
    <section class="panel">
      <div class="panel-head"><h2>Vista por especialidades</h2><span class="panel-note">Computación y Ejecutivo Bilingüe</span></div>

      @if (!store.overview()?.hasData && store.overview()) {
        <div class="no-data" role="status"><strong>Sin registros hoy</strong><p>{{ store.overview()?.message }}</p></div>
      }

      <div class="dir-filters">
        <select aria-label="Especialidad" (change)="specialty.set(val($event))">
          <option value="">Todas las especialidades</option>
          @for (s of specialties(); track s) { <option [value]="s">{{ s }}</option> }
        </select>
        <select aria-label="Estado" (change)="state.set(val($event))">
          <option value="">Todos los estados</option>
          @for (s of states; track s.key) { <option [value]="s.key">{{ s.label }}</option> }
        </select>
        <input type="search" placeholder="Buscar alumno o matrícula" aria-label="Buscar" (input)="search.set(val($event))" />
      </div>

      <app-students-table [students]="filtered()" />
    </section>
  `,
})
export class DirectivoEspecialidadesComponent {
  protected readonly store = inject(DirectivoStore);
  protected readonly specialty = signal('');
  protected readonly state = signal('');
  protected readonly search = signal('');

  protected readonly states = Object.entries(STATE_LABELS).map(([key, label]) => ({ key, label }));

  protected readonly specialties = computed(() =>
    [...new Set((this.store.overview()?.students ?? []).map((s) => s.specialty))].sort()
  );

  protected readonly filtered = computed<StudentDayStatus[]>(() => {
    const term = this.search().trim().toLowerCase();
    return (this.store.overview()?.students ?? []).filter(
      (s) =>
        (!this.specialty() || s.specialty === this.specialty()) &&
        (!this.state() || s.state === this.state()) &&
        (!term || s.fullName.toLowerCase().includes(term) || s.matricula.toLowerCase().includes(term))
    );
  });

  protected val(event: Event): string {
    return (event.target as HTMLInputElement | HTMLSelectElement).value;
  }
}
