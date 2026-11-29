import { Component, inject } from '@angular/core';
import { AlumnoStore } from './alumno.store';

@Component({
  selector: 'app-alumno-datos',
  standalone: true,
  template: `
    <section class="panel">
      <div class="panel-head">
        <h2>Mis datos escolares</h2>
        <span class="panel-note">Información visible para consulta</span>
      </div>

      <div class="data-grid">
        <div class="data-item">
          <span>Nombre completo</span>
          <strong>{{ store.perfil().nombre }}</strong>
        </div>
        <div class="data-item">
          <span>Usuario</span>
          <strong>{{ store.perfil().usuario }}</strong>
        </div>
        <div class="data-item">
          <span>Matrícula</span>
          <strong>{{ store.perfil().matricula ?? 'No disponible' }}</strong>
        </div>
        <div class="data-item">
          <span>Especialidad</span>
          <strong>{{ store.perfil().especialidad ?? 'No disponible' }}</strong>
        </div>
        <div class="data-item">
          <span>Semestre</span>
          <strong>{{ store.perfil().semestre ?? 'No disponible' }}</strong>
        </div>
        <div class="data-item">
          <span>Grupo</span>
          <strong>{{ store.perfil().grupo ?? 'No disponible' }}</strong>
        </div>
        <div class="data-item">
          <span>Teléfono de tutor</span>
          <strong>{{ store.perfil().telefonoTutor ?? 'No disponible' }}</strong>
        </div>
        <div class="data-item">
          <span>Correo institucional</span>
          <strong>{{ store.perfil().correo ?? 'No disponible' }}</strong>
        </div>
        <div class="data-item">
          <span>Estado actual</span>
          <strong>{{ store.estado().label }}</strong>
        </div>
      </div>

      <p class="panel-foot">
        Si algún dato no es correcto, repórtalo con el área administrativa para que sea revisado.
      </p>
    </section>
  `,
})
export class DatosComponent {
  protected readonly store = inject(AlumnoStore);
}
