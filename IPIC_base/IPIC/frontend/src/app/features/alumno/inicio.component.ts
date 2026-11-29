import { DatePipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { AlumnoStore } from './alumno.store';

@Component({
  selector: 'app-alumno-inicio',
  standalone: true,
  imports: [DatePipe],
  template: `
    <section class="panel hero">
      <div>
        <span class="eyebrow">BIENVENIDO</span>
        <h2 class="hero-name">{{ store.auth.fullName() }}</h2>
        <p class="hero-text">
          Aquí puedes revisar tu estado actual dentro de la institución, tu último registro y el
          historial de tus entradas y salidas.
        </p>
      </div>
      <div class="status-ring status-{{ store.estado().cls }}">
        <small>Estado actual</small>
        <strong>{{ store.estado().label }}</strong>
      </div>
    </section>

    @if (store.error()) {
      <div class="notice" role="alert">{{ store.error() }}</div>
    }

    <section class="stats">
      <article class="panel stat">
        <span class="stat-label">Última entrada</span>
        <strong class="stat-value">
          @if (store.ultimaEntrada(); as d) { {{ d | date: 'HH:mm' }} } @else { --- }
        </strong>
        <span class="stat-hint">
          {{ store.ultimaEntrada() ? 'Registro más reciente de hoy' : 'Sin entrada hoy' }}
        </span>
      </article>

      <article class="panel stat">
        <span class="stat-label">Última salida</span>
        <strong class="stat-value">
          @if (store.ultimaSalida(); as d) { {{ d | date: 'HH:mm' }} } @else { --- }
        </strong>
        <span class="stat-hint">
          {{ store.ultimaSalida() ? 'Salida registrada hoy' : 'Salida pendiente' }}
        </span>
      </article>

      <article class="panel stat">
        <span class="stat-label">Retardos</span>
        <strong class="stat-value">{{ store.retardos() }}</strong>
        <span class="stat-hint">Entradas fuera de horario (30 días)</span>
      </article>

      <article class="panel stat">
        <span class="stat-label">Registros completos</span>
        <strong class="stat-value">
          @if (store.registrosCompletos() !== null) { {{ store.registrosCompletos() }}% } @else { --- }
        </strong>
        <span class="stat-hint">Entradas y salidas cerradas</span>
      </article>
    </section>
  `,
})
export class InicioComponent {
  protected readonly store = inject(AlumnoStore);
}
