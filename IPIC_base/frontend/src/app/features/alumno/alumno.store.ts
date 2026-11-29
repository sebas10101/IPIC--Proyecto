import { HttpErrorResponse } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { AttendanceService } from '../../core/attendance.service';
import { AuthService } from '../../core/auth.service';
import { AttendanceItem, StudentProfile } from '../../core/models';

// Hora límite de entrada: después de esta hora cuenta como retardo.
// Ajusta estos valores al horario real de la preparatoria.
const LIMITE_ENTRADA_HORA = 7;
const LIMITE_ENTRADA_MIN = 30;

export type EstadoClase = 'in' | 'out' | 'none';

// Estado compartido entre las secciones del panel (historial y datos derivados).
// Se provee en AlumnoShellComponent, así se destruye al cerrar sesión.
@Injectable()
export class AlumnoStore {
  readonly auth = inject(AuthService);
  private readonly attendance = inject(AttendanceService);

  readonly history = signal<AttendanceItem[]>([]);
  readonly profile = signal<StudentProfile | null>(null);
  readonly loading = signal(false);
  readonly error = signal('');

  readonly iniciales = computed(() => {
    const parts = this.auth.fullName().trim().split(/\s+/).filter(Boolean);
    return parts
      .slice(0, 2)
      .map((p) => p[0].toUpperCase())
      .join('');
  });

  // Datos escolares que vienen de la base de datos (GET /api/v1/me/profile).
  readonly perfil = computed(() => {
    const p = this.profile();
    return {
      nombre: p?.fullName ?? this.auth.fullName(),
      usuario: p?.username ?? this.auth.session()?.username ?? '',
      matricula: p?.matricula ?? null,
      especialidad: p?.specialty ?? null,
      semestre: p ? `${p.semester}°` : null,
      grupo: p?.group ?? null,
      telefonoTutor: p?.tutorPhone ?? null,
      correo: p?.institutionalEmail ?? null,
    };
  });

  private readonly hoy = computed(() => {
    const today = new Date().toDateString();
    return this.history().filter((r) => r.scanDate.toDateString() === today);
  });

  // Estado según el último movimiento registrado hoy.
  readonly estado = computed<{ label: string; cls: EstadoClase }>(() => {
    const todays = this.hoy();
    if (todays.length === 0) return { label: 'Sin registro', cls: 'none' };
    return todays[0].type === 'Entry'
      ? { label: 'Dentro', cls: 'in' }
      : { label: 'Fuera', cls: 'out' };
  });

  readonly ultimaEntrada = computed(
    () => this.hoy().find((r) => r.type === 'Entry')?.scanDate ?? null
  );

  readonly ultimaSalida = computed(
    () => this.hoy().find((r) => r.type === 'Exit')?.scanDate ?? null
  );

  // Movimientos agrupados por día (del historial cargado, últimos 30 días).
  private readonly dias = computed(() => {
    const map = new Map<string, AttendanceItem[]>();
    for (const r of this.history()) {
      const key = r.scanDate.toDateString();
      const list = map.get(key) ?? [];
      list.push(r);
      map.set(key, list);
    }
    return [...map.values()];
  });

  // Días cuya primera entrada fue después de la hora límite.
  readonly retardos = computed(() => {
    let total = 0;
    for (const dia of this.dias()) {
      const entradas = dia.filter((r) => r.type === 'Entry');
      if (entradas.length === 0) continue;
      const primera = entradas.reduce((a, b) => (a.scanDate < b.scanDate ? a : b)).scanDate;
      const minutos = primera.getHours() * 60 + primera.getMinutes();
      if (minutos > LIMITE_ENTRADA_HORA * 60 + LIMITE_ENTRADA_MIN) total++;
    }
    return total;
  });

  // Porcentaje de días con entrada que también tienen salida.
  readonly registrosCompletos = computed(() => {
    let conEntrada = 0;
    let cerrados = 0;
    for (const dia of this.dias()) {
      if (!dia.some((r) => r.type === 'Entry')) continue;
      conEntrada++;
      if (dia.some((r) => r.type === 'Exit')) cerrados++;
    }
    return conEntrada === 0 ? null : Math.round((cerrados / conEntrada) * 100);
  });

  loadProfile(): void {
    this.attendance.getMyProfile().subscribe({
      next: (p) => this.profile.set(p),
      error: () => {
        // Si falla, "Mis datos" muestra "No disponible"; se reintenta en la siguiente actualización.
      },
    });
  }

  // silent = true: actualización en segundo plano (sin spinner ni mensajes de error).
  load(silent = false): void {
    if (!this.profile()) this.loadProfile();

    if (!silent) {
      this.loading.set(true);
      this.error.set('');
    }

    this.attendance.getMyHistory().subscribe({
      next: (items) => {
        this.history.set(items);
        if (!silent) this.loading.set(false);
      },
      error: (err: HttpErrorResponse) => {
        if (silent) return;
        this.loading.set(false);
        this.error.set(
          err.status === 0
            ? 'No hay conexión con el servidor. Intenta de nuevo en unos momentos.'
            : 'No se pudo recuperar el historial. Intenta de nuevo.'
        );
      },
    });
  }
}
