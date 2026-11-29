import { DatePipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { AlumnoStore } from './alumno.store';

@Component({
  selector: 'app-alumno-historial',
  standalone: true,
  imports: [DatePipe],
  template: `
    <section class="panel">
      <div class="panel-head">
        <h2>Mi historial</h2>
        <button
          type="button"
          class="btn-ghost"
          (click)="store.load()"
          [disabled]="store.loading()"
        >
          Actualizar
        </button>
      </div>

      @if (store.loading()) {
        <p class="empty">Cargando historial...</p>
      } @else if (store.error()) {
        <div class="notice" role="alert">{{ store.error() }}</div>
      } @else if (store.history().length === 0) {
        <p class="empty">Todavía no tienes movimientos registrados.</p>
      } @else {
        <div class="table-scroll">
          <table class="hist">
            <thead>
              <tr>
                <th>Fecha</th>
                <th>Hora</th>
                <th>Movimiento</th>
              </tr>
            </thead>
            <tbody>
              @for (r of store.history(); track $index) {
                <tr>
                  <td>{{ r.scanDate | date: 'dd/MM/yyyy' }}</td>
                  <td>{{ r.scanDate | date: 'HH:mm' }}</td>
                  <td>
                    <span class="tag tag-{{ r.type === 'Entry' ? 'in' : 'out' }}">
                      {{ r.type === 'Entry' ? 'Entrada' : 'Salida' }}
                    </span>
                  </td>
                </tr>
              }
            </tbody>
          </table>
        </div>
      }
    </section>
  `,
})
export class HistorialComponent {
  protected readonly store = inject(AlumnoStore);
}
