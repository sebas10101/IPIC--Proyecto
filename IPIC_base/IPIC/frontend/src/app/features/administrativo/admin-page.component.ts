import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { AdminStore } from './admin.store';

@Component({
 selector: 'app-admin-page', standalone: true, imports: [DatePipe],
 template: `
  @if (store.error()) { <div class="notice" role="alert">{{ store.error() }}</div> }
  @if (store.message()) { <div class="admin-success">{{ store.message() }}</div> }
  @if (store.loading()) { <div class="panel empty">Cargando información...</div> }

  @if (section === 'inicio') {
   <section class="panel admin-welcome"><div><span class="eyebrow">RESUMEN INSTITUCIONAL</span><h2>Control de asistencia</h2><p>Consulta el estado de los accesos y los movimientos registrados durante la jornada.</p></div><div class="reader-state"><span class="reader-dot"></span><div><small>Estado del lector</small><strong>{{ store.dashboard()?.reader?.connected ? 'Conectado' : 'Desconectado' }}</strong></div></div></section>
   <section class="stats admin-stats">
    @for (item of metrics; track item.key) { <article class="panel stat"><span class="stat-label">{{ item.label }}</span><strong class="stat-value">{{ store.dashboard()?.[item.key] ?? '—' }}</strong><span class="stat-hint">{{ item.hint }}</span></article> }
   </section>
   <section class="panel"><div class="panel-head"><h2>Movimientos recientes</h2><span class="panel-note">Actividad más reciente</span></div>
    @if ((store.dashboard()?.recentMovements ?? []).length) { <div class="table-scroll"><table class="hist"><thead><tr><th>Alumno</th><th>Matrícula</th><th>Movimiento</th><th>Fecha y hora</th></tr></thead><tbody>@for (m of store.dashboard()?.recentMovements; track $index) { <tr><td>{{ m.studentName }}</td><td>{{ m.matricula }}</td><td><span class="tag" [class.tag-in]="m.type === 'Entry'">{{ m.type === 'Entry' ? 'Entrada' : 'Salida' }}</span></td><td>{{ m.scanDateTime | date:'dd/MM/yyyy HH:mm' }}</td></tr> }</tbody></table></div> } @else { <p class="empty">No hay movimientos recientes para mostrar.</p> }
   </section>
  }

  @if (section === 'alumnos') {
   <section class="panel"><div class="panel-head"><div><h2>Directorio de alumnos</h2><p class="panel-note">Busca por nombre o matrícula y aplica filtros.</p></div><button class="btn-ghost" (click)="search()">Actualizar</button></div>
    <div class="admin-filters"><input #q placeholder="Nombre o matrícula" (input)="searchText = q.value"><select #sp (change)="specialty = sp.value"><option value="">Todas las especialidades</option>@for (s of store.filters()?.specialties ?? []; track s) { <option [value]="s">{{ s }}</option> }</select><select #sm (change)="semester = sm.value"><option value="">Todos los semestres</option>@for (s of store.filters()?.semesters ?? [1,2,3,4,5,6]; track s) { <option [value]="s">{{ s }}°</option> }</select><select #st (change)="status = st.value"><option value="">Todos los estados</option>@for (s of store.filters()?.statuses ?? ['Activo','Inactivo','Baja']; track s) { <option [value]="s">{{ s }}</option> }</select><button class="btn-gold" (click)="search()">Buscar</button></div>
    <div class="table-scroll"><table class="hist"><thead><tr><th>Matrícula</th><th>Nombre</th><th>Especialidad</th><th>Semestre</th><th>Estado</th><th>Hoy</th></tr></thead><tbody>@for (s of store.students(); track s.studentId) { <tr><td>{{ s.matricula }}</td><td>{{ s.fullName }}</td><td>{{ s.specialty }}</td><td>{{ s.semester }}°</td><td>{{ s.status }}</td><td>{{ s.todayState }}</td></tr> } @empty { <tr><td colspan="6" class="empty">Realiza una búsqueda para consultar alumnos.</td></tr> }</tbody></table></div>
    <p class="panel-foot">Resultados: {{ store.studentPage()?.total ?? store.students().length }}</p>
   </section>
  }

  @if (section === 'incidencias') {
   <section class="panel"><div class="panel-head"><div><h2>Incidencias y alertas</h2><p class="panel-note">Retardos frecuentes, ausencias y registros inusuales.</p></div><select #filter (change)="onIncidentFilter(filter.value)"><option value="">Todas</option><option value="Pendiente">Pendientes</option><option value="Atendida">Atendidas</option></select></div>
    <div class="table-scroll"><table class="hist"><thead><tr><th>Alumno</th><th>Tipo</th><th>Fecha</th><th>Descripción</th><th>Prioridad</th><th>Estado / acción</th></tr></thead><tbody>@for (i of store.incidents(); track i.id) { <tr><td>{{ i.studentName }}<small class="admin-subline">{{ i.matricula }}</small></td><td>{{ typeName(i.type) }}</td><td>{{ i.date }}</td><td>{{ i.description }}</td><td><span class="severity">{{ i.severity }}</span></td><td>@if (i.status === 'Pendiente') { <button class="btn-ghost" (click)="resolve(i.id)">Atender</button> } @else { <span class="tag tag-in">Atendida</span> }</td></tr> } @empty { <tr><td colspan="6" class="empty">No se encontraron incidencias.</td></tr> }</tbody></table></div>
   </section>
  }

  @if (section === 'movimientos') {
   <section class="panel"><div class="panel-head"><div><h2>Movimientos del día</h2><p class="panel-note">Consulta las entradas y salidas registradas.</p></div><div class="admin-inline"><input type="date" #day><button class="btn-ghost" (click)="onQueryMovements(day.value)">Consultar</button></div></div>
    <div class="table-scroll"><table class="hist"><thead><tr><th>Alumno</th><th>Matrícula</th><th>Movimiento</th><th>Fecha y hora</th><th>Origen</th></tr></thead><tbody>@for (m of store.movements(); track $index) { <tr><td>{{ m.studentName }}</td><td>{{ m.matricula ?? m.studentId }}</td><td>{{ m.type === 'Entry' ? 'Entrada' : 'Salida' }}</td><td>{{ (m.scanDateTime ?? m.scanDate) | date:'dd/MM/yyyy HH:mm' }}</td><td>{{ m.source ?? 'Lector QR' }}</td></tr> } @empty { <tr><td colspan="5" class="empty">Selecciona una fecha y consulta los movimientos.</td></tr> }</tbody></table></div>
   </section>
  }

  @if (section === 'registro-manual') {
   <section class="panel admin-form-panel"><div class="panel-head"><div><h2>Registro manual de asistencia</h2><p class="panel-note">Utiliza esta opción cuando el lector QR no esté disponible.</p></div></div>
    <form (submit)="submitManual($event)">
      <label for="matricula">Matrícula del alumno</label><input id="matricula" name="matricula" required placeholder="Ej. 2024025">
      <label for="movementType">Tipo de movimiento</label><select id="movementType" name="type"><option value="Entry">Entrada</option><option value="Exit">Salida</option></select>
      <label for="reason">Motivo del registro</label><textarea id="reason" name="reason" required minlength="5" rows="4" placeholder="Describe por qué se realiza el registro manual"></textarea>
      <button class="btn-gold" type="submit" [disabled]="store.loading()">Guardar movimiento</button>
    </form>
   </section>
  }
 `
})
export class AdminPageComponent implements OnInit, OnDestroy {
 protected readonly store = inject(AdminStore);
 private readonly route = inject(ActivatedRoute);
 section = 'inicio'; searchText = ''; specialty = ''; semester = ''; status = '';
 incidentStatus = ''; movementDate = '';
 private timer?: ReturnType<typeof setInterval>;
 readonly metrics = [
  { key: 'totalActiveStudents', label: 'Alumnos activos', hint: 'Matrícula activa' },
  { key: 'presentToday', label: 'Presentes hoy', hint: 'Con al menos una entrada' },
  { key: 'insideNow', label: 'Dentro de la institución', hint: 'Sin salida registrada' },
  { key: 'lateToday', label: 'Retardos de hoy', hint: 'Entradas fuera de horario' },
  { key: 'absentToday', label: 'Ausencias', hint: 'Según horario institucional' },
  { key: 'pendingIncidents', label: 'Incidencias pendientes', hint: 'Requieren seguimiento' }
 ];
 ngOnInit(): void {
  this.route.url.subscribe(segments => {
   this.section = segments[0]?.path || 'inicio';
   if (this.section === 'inicio') this.store.loadDashboard();
   if (this.section === 'alumnos') { this.store.loadFilters(); this.search(); }
   if (this.section === 'incidencias') this.store.loadIncidents(this.incidentStatus);
   if (this.section === 'movimientos') this.store.loadMovements(this.movementDate);
  });
  // Actualización automática: los movimientos nuevos aparecen sin pulsar "Actualizar".
  this.timer = setInterval(() => this.refresh(), 5000);
 }
 ngOnDestroy(): void { if (this.timer) clearInterval(this.timer); }
 refresh(): void {
  if (this.section === 'inicio') this.store.loadDashboard(true);
  if (this.section === 'alumnos') this.store.searchStudents(this.searchText, this.specialty, this.semester, this.status, true);
  if (this.section === 'incidencias') this.store.loadIncidents(this.incidentStatus, true);
  if (this.section === 'movimientos') this.store.loadMovements(this.movementDate, true);
 }
 onIncidentFilter(value: string): void { this.incidentStatus = value; this.store.loadIncidents(value); }
 onQueryMovements(value: string): void { this.movementDate = value; this.store.loadMovements(value); }
 search(): void { this.store.searchStudents(this.searchText, this.specialty, this.semester, this.status); }
 resolve(id: string): void { const note = window.prompt('Nota opcional para dejar evidencia de la atención:') ?? ''; this.store.resolve(id, note); }
 typeName(type: string): string { return ({ RetardosFrecuentes: 'Retardos frecuentes', Ausencia: 'Ausencia', RegistroInusual: 'Registro inusual' } as Record<string,string>)[type] ?? type; }
 submitManual(event: Event): void {
  event.preventDefault(); const form = event.target as HTMLFormElement; const data = new FormData(form);
  this.store.register({ matricula: String(data.get('matricula')), type: String(data.get('type')), reason: String(data.get('reason')) });
  form.reset();
 }
}
