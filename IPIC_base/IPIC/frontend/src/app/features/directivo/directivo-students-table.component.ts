import { Component, input } from '@angular/core';
import { STATE_LABELS, StudentDayStatus } from './directivo.models';

// Tabla de alumnos con su estado del día. La usan las vistas por especialidad y por semestre.
@Component({
  selector: 'app-students-table',
  standalone: true,
  template: `
    <div class="table-scroll">
      <table class="hist">
        <thead><tr><th>Alumno</th><th>Matrícula</th><th>Especialidad</th><th>Semestre</th><th>Estado</th></tr></thead>
        <tbody>
          @for (s of students(); track s.studentId) {
            <tr>
              <td>{{ s.fullName }}</td><td>{{ s.matricula }}</td><td>{{ s.specialty }}</td><td>{{ s.semester }}</td>
              <td><span [class]="'state state-' + s.state">{{ label(s.state) }}</span></td>
            </tr>
          } @empty {
            <tr><td colspan="5" class="empty">No se encontraron alumnos con los filtros indicados.</td></tr>
          }
        </tbody>
      </table>
    </div>
    <p class="panel-foot">Resultados: {{ students().length }}</p>
  `,
})
export class StudentsTableComponent {
  readonly students = input.required<StudentDayStatus[]>();

  protected label(state: StudentDayStatus['state']): string {
    return STATE_LABELS[state];
  }
}
