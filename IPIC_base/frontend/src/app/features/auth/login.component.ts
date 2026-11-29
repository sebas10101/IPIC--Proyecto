import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';

type LoginField = 'username' | 'password' | 'profile';

const FIELD_LABELS: Record<LoginField, string> = {
  username: 'usuario',
  password: 'contraseña',
  profile: 'perfil',
};

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule],
  template: `
    <main class="auth-page">
      <section class="auth-card">
        <div class="auth-brand">
          <div class="brand-logo">IPIC</div>
          <div>
            <div class="brand-title">Control Escolar</div>
            <div class="brand-sub">Control de acceso y seguimiento escolar</div>
          </div>
        </div>

        <h1 class="auth-title">Iniciar sesión</h1>
        <p class="auth-text">Ingresa con tu usuario, contraseña y perfil para continuar.</p>

        @if (expired) {
          <div class="auth-warn" role="alert">Tu sesión expiró. Inicia sesión de nuevo.</div>
        }
        @if (errorMessage()) {
          <div class="notice" role="alert">{{ errorMessage() }}</div>
        }

        <form [formGroup]="form" (ngSubmit)="submit()" novalidate class="auth-form">
          <label for="username">Usuario</label>
          <input
            id="username"
            type="text"
            formControlName="username"
            autocomplete="username"
            [class.invalid]="showError('username')"
          />
          @if (showError('username')) {
            <small class="field-error">Ingresa tu usuario.</small>
          }

          <label for="password">Contraseña</label>
          <input
            id="password"
            type="password"
            formControlName="password"
            autocomplete="current-password"
            [class.invalid]="showError('password')"
          />
          @if (showError('password')) {
            <small class="field-error">Ingresa tu contraseña.</small>
          }

          <label for="profile">Perfil</label>
          <select id="profile" formControlName="profile" [class.invalid]="showError('profile')">
            <option value="" disabled>Selecciona tu perfil</option>
            @for (p of profiles; track p.value) {
              <option [value]="p.value">{{ p.label }}</option>
            }
          </select>
          @if (showError('profile')) {
            <small class="field-error">Selecciona tu perfil.</small>
          }

          <button type="submit" class="btn-gold auth-submit" [disabled]="loading()">
            @if (loading()) { Validando... } @else { Iniciar sesión }
          </button>
        </form>
      </section>
    </main>
  `,
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  // value = nombre del rol en el backend.
  readonly profiles = [
    { value: 'Alumno', label: 'Estudiante' },
    { value: 'Administrativo', label: 'Administrativo' },
    { value: 'Directivo', label: 'Directivo' },
    { value: 'ScannerDevice', label: 'Lector de puerta' },
  ];

  readonly form = this.fb.nonNullable.group({
    username: ['', [Validators.required]],
    password: ['', [Validators.required]],
    profile: ['', [Validators.required]],
  });

  readonly loading = signal(false);
  readonly errorMessage = signal('');
  readonly expired = this.route.snapshot.queryParamMap.has('expired');

  constructor() {
    if (this.auth.isAuthenticated()) {
      const destination = this.destinationForRole(this.auth.role() ?? '');
      if (destination) {
        this.router.navigateByUrl(destination, { replaceUrl: true });
      }
    }
  }

  showError(name: LoginField): boolean {
    const control = this.form.controls[name];
    return control.invalid && control.touched;
  }

  submit(): void {
    if (this.loading()) return;
    this.errorMessage.set('');

    // Historia 01, escenario 2: se indica cuáles campos faltan.
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      const missing = (Object.keys(FIELD_LABELS) as LoginField[])
        .filter((name) => this.form.controls[name].invalid)
        .map((name) => FIELD_LABELS[name]);
      this.errorMessage.set(`Completa los campos obligatorios: ${missing.join(', ')}.`);
      return;
    }

    const { username, password, profile } = this.form.getRawValue();
    this.loading.set(true);

    this.auth.login(username.trim(), password, profile).subscribe({
      next: (session) => {
        const destination = this.destinationForRole(session.role);
        if (!destination) {
          // Historia 03, escenario 4: rol no reconocido, sin permisos adicionales.
          this.fail(`No hay un panel disponible para el perfil ${session.role}. Solicita asistencia al administrador.`);
          return;
        }

        this.auth.startSession(session);
        this.loading.set(false);
        this.router.navigateByUrl(destination, { replaceUrl: true });
      },
      error: (err: HttpErrorResponse) => this.fail(this.messageFor(err)),
    });
  }

  private destinationForRole(role: string): string | null {
    switch (role.trim().toLocaleLowerCase()) {
      case 'alumno':
        return '/alumno';
      case 'administrativo':
        return '/administrativo';
      case 'directivo':
        return '/directivo';
      case 'scannerdevice':
        return '/lector';
      default:
        return null;
    }
  }

  private fail(message: string): void {
    this.loading.set(false);
    this.errorMessage.set(message);
  }

  private messageFor(err: HttpErrorResponse): string {
    if (err.status === 0) {
      return 'No es posible validar las credenciales: no hay conexión con el servidor.';
    }
    if (err.status === 400) {
      return err.error?.message ?? 'Revisa los datos ingresados.';
    }
    if (err.status === 401) {
      return err.error?.message ?? 'Usuario o contraseña incorrectos.';
    }
    if (err.status === 403) {
      return err.error?.message ?? 'Tu cuenta no tiene acceso al sistema.';
    }
    if (err.status === 423 || err.status === 429) {
      return err.error?.message ?? 'Acceso bloqueado temporalmente por demasiados intentos fallidos.';
    }
    if (err.status === 503) {
      return err.error?.message ?? 'El servicio no está disponible en este momento. Intenta de nuevo.';
    }
    return 'Ocurrió un error inesperado. Intenta de nuevo.';
  }
}
