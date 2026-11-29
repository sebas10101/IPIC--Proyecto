import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';

type LoginField = 'username' | 'password';
type RegisterField =
  | 'fullName'
  | 'username'
  | 'password'
  | 'confirmPassword'
  | 'specialty'
  | 'semester'
  | 'group'
  | 'tutorPhone'
  | 'institutionalEmail';

// Al menos 8 caracteres, con letras y números (misma regla que el backend).
const strongPassword = (control: AbstractControl): ValidationErrors | null => {
  const value = String(control.value ?? '');
  return value.length >= 8 && /[A-Za-z]/.test(value) && /\d/.test(value) ? null : { weak: true };
};

const passwordsMatch = (group: AbstractControl): ValidationErrors | null => {
  const password = group.get('password')?.value;
  const confirm = group.get('confirmPassword')?.value;
  return password === confirm ? null : { mismatch: true };
};

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule],
  template: `
    <main class="auth-page">
      <section class="auth-card" [class.auth-wide]="mode() === 'register'">
        <div class="auth-brand">
          <div class="brand-logo">IPIC</div>
          <div>
            <div class="brand-title">Control Escolar</div>
            <div class="brand-sub">Control de acceso y seguimiento escolar</div>
          </div>
        </div>

        @if (mode() === 'login') {
          <h1 class="auth-title">Iniciar sesión</h1>
          <p class="auth-text">Ingresa con tu usuario y contraseña para continuar.</p>

          @if (expired) {
            <div class="auth-warn" role="alert">Tu sesión expiró. Inicia sesión de nuevo.</div>
          }
          @if (successMessage()) {
            <div class="admin-success" role="status">{{ successMessage() }}</div>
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

            <button type="submit" class="btn-gold auth-submit" [disabled]="loading()">
              @if (loading()) { Validando... } @else { Iniciar sesión }
            </button>
          </form>

          <p class="auth-switch">
            ¿Eres alumno y aún no tienes cuenta?
            <button type="button" class="auth-link" (click)="switchTo('register')">Regístrate</button>
          </p>
        } @else {
          <h1 class="auth-title">Crear cuenta de alumno</h1>
          <p class="auth-text">
            Completa tus datos escolares. Tu matrícula se genera automáticamente al registrarte.
          </p>

          @if (errorMessage()) {
            <div class="notice" role="alert">{{ errorMessage() }}</div>
          }

          <form [formGroup]="registerForm" (ngSubmit)="submitRegister()" novalidate class="auth-form">
            <div class="auth-grid">
              <div class="auth-field auth-full">
                <label for="r-fullName">Nombre completo</label>
                <input
                  id="r-fullName"
                  type="text"
                  formControlName="fullName"
                  autocomplete="name"
                  [class.invalid]="showRegisterError('fullName')"
                />
                @if (showRegisterError('fullName')) {
                  <small class="field-error">Ingresa tu nombre completo (mínimo 3 caracteres).</small>
                }
              </div>

              <div class="auth-field">
                <label for="r-username">Usuario</label>
                <input
                  id="r-username"
                  type="text"
                  formControlName="username"
                  autocomplete="username"
                  [class.invalid]="showRegisterError('username')"
                />
                @if (showRegisterError('username')) {
                  <small class="field-error">
                    De 4 a 30 caracteres: letras, números, punto, guion o guion bajo.
                  </small>
                }
              </div>

              <div class="auth-field">
                <label for="r-email">Correo institucional</label>
                <input
                  id="r-email"
                  type="email"
                  formControlName="institutionalEmail"
                  autocomplete="email"
                  placeholder="nombre.apellido@ipic.edu.mx"
                  [class.invalid]="showRegisterError('institutionalEmail')"
                />
                @if (showRegisterError('institutionalEmail')) {
                  <small class="field-error">Ingresa un correo válido.</small>
                }
              </div>

              <div class="auth-field">
                <label for="r-password">Contraseña</label>
                <input
                  id="r-password"
                  type="password"
                  formControlName="password"
                  autocomplete="new-password"
                  [class.invalid]="showRegisterError('password')"
                />
                @if (showRegisterError('password')) {
                  <small class="field-error">Mínimo 8 caracteres, con letras y números.</small>
                }
              </div>

              <div class="auth-field">
                <label for="r-confirm">Confirmar contraseña</label>
                <input
                  id="r-confirm"
                  type="password"
                  formControlName="confirmPassword"
                  autocomplete="new-password"
                  [class.invalid]="showConfirmError()"
                />
                @if (showConfirmError()) {
                  <small class="field-error">Las contraseñas no coinciden.</small>
                }
              </div>

              <div class="auth-field auth-full">
                <label for="r-specialty">Especialidad</label>
                <select
                  id="r-specialty"
                  formControlName="specialty"
                  [class.invalid]="showRegisterError('specialty')"
                >
                  <option value="" disabled>Selecciona tu especialidad</option>
                  @for (s of specialties; track s) {
                    <option [value]="s">{{ s }}</option>
                  }
                </select>
                @if (showRegisterError('specialty')) {
                  <small class="field-error">Selecciona una especialidad.</small>
                }
              </div>

              <div class="auth-field">
                <label for="r-semester">Semestre</label>
                <select
                  id="r-semester"
                  formControlName="semester"
                  [class.invalid]="showRegisterError('semester')"
                >
                  <option value="" disabled>Selecciona</option>
                  @for (n of semesters; track n) {
                    <option [value]="n">{{ n }}°</option>
                  }
                </select>
                @if (showRegisterError('semester')) {
                  <small class="field-error">Selecciona tu semestre.</small>
                }
              </div>

              <div class="auth-field">
                <label for="r-group">Grupo</label>
                <select
                  id="r-group"
                  formControlName="group"
                  [class.invalid]="showRegisterError('group')"
                >
                  <option value="" disabled>Selecciona</option>
                  @for (g of groups; track g) {
                    <option [value]="g">{{ g }}</option>
                  }
                </select>
                @if (showRegisterError('group')) {
                  <small class="field-error">Selecciona tu grupo.</small>
                }
              </div>

              <div class="auth-field auth-full">
                <label for="r-phone">Teléfono de tutor</label>
                <input
                  id="r-phone"
                  type="tel"
                  inputmode="numeric"
                  maxlength="10"
                  formControlName="tutorPhone"
                  placeholder="10 dígitos"
                  [class.invalid]="showRegisterError('tutorPhone')"
                />
                @if (showRegisterError('tutorPhone')) {
                  <small class="field-error">Ingresa un teléfono de 10 dígitos.</small>
                }
              </div>
            </div>

            <button type="submit" class="btn-gold auth-submit" [disabled]="loading()">
              @if (loading()) { Registrando... } @else { Crear cuenta }
            </button>
          </form>

          <p class="auth-switch">
            ¿Ya tienes cuenta?
            <button type="button" class="auth-link" (click)="switchTo('login')">Inicia sesión</button>
          </p>
        }
      </section>
    </main>
  `,
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  readonly specialties = ['Computación', 'Ejecutivo Bilingüe'];
  readonly semesters = [1, 2, 3, 4, 5, 6];
  readonly groups = ['A', 'B'];

  readonly mode = signal<'login' | 'register'>('login');

  readonly form = this.fb.nonNullable.group({
    username: ['', [Validators.required]],
    password: ['', [Validators.required]],
  });

  readonly registerForm = this.fb.nonNullable.group(
    {
      fullName: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(120)]],
      username: ['', [Validators.required, Validators.pattern(/^[a-zA-Z0-9._-]{4,30}$/)]],
      password: ['', [Validators.required, strongPassword]],
      confirmPassword: ['', [Validators.required]],
      specialty: ['', [Validators.required]],
      semester: ['', [Validators.required]],
      group: ['', [Validators.required]],
      tutorPhone: ['', [Validators.required, Validators.pattern(/^\d{10}$/)]],
      institutionalEmail: ['', [Validators.required, Validators.email]],
    },
    { validators: [passwordsMatch] }
  );

  readonly loading = signal(false);
  readonly errorMessage = signal('');
  readonly successMessage = signal('');
  readonly expired = this.route.snapshot.queryParamMap.has('expired');

  constructor() {
    if (this.auth.isAuthenticated()) {
      const destination = this.destinationForRole(this.auth.role() ?? '');
      if (destination) {
        this.router.navigateByUrl(destination, { replaceUrl: true });
      }
    }
  }

  switchTo(mode: 'login' | 'register'): void {
    this.errorMessage.set('');
    this.successMessage.set('');
    this.mode.set(mode);
  }

  showError(name: LoginField): boolean {
    const control = this.form.controls[name];
    return control.invalid && control.touched;
  }

  showRegisterError(name: RegisterField): boolean {
    const control = this.registerForm.controls[name];
    return control.invalid && control.touched;
  }

  showConfirmError(): boolean {
    const confirm = this.registerForm.controls.confirmPassword;
    return confirm.touched && (confirm.invalid || this.registerForm.hasError('mismatch'));
  }

  submit(): void {
    if (this.loading()) return;
    this.errorMessage.set('');
    this.successMessage.set('');

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { username, password } = this.form.getRawValue();
    this.loading.set(true);

    // El perfil (alumno, administrativo...) lo define la cuenta: no se elige al entrar.
    this.auth.login(username.trim(), password).subscribe({
      next: (session) => {
        const destination = this.destinationForRole(session.role);
        if (!destination) {
          this.fail(`No hay un panel disponible para el perfil ${session.role}.`);
          return;
        }

        this.auth.startSession(session);
        this.loading.set(false);
        this.router.navigateByUrl(destination, { replaceUrl: true });
      },
      error: (err: HttpErrorResponse) => this.fail(this.messageFor(err)),
    });
  }

  submitRegister(): void {
    if (this.loading()) return;
    this.errorMessage.set('');

    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    const v = this.registerForm.getRawValue();
    this.loading.set(true);

    this.auth
      .register({
        fullName: v.fullName.trim(),
        username: v.username.trim(),
        password: v.password,
        specialty: v.specialty,
        semester: Number(v.semester),
        group: v.group,
        tutorPhone: v.tutorPhone.trim(),
        institutionalEmail: v.institutionalEmail.trim(),
      })
      .subscribe({
        next: (student) => {
          this.loading.set(false);
          this.registerForm.reset();
          this.form.reset({ username: student.username, password: '' });
          this.errorMessage.set('');
          this.mode.set('login');
          this.successMessage.set(
            `Cuenta creada. Tu matrícula es ${student.matricula}. Ya puedes iniciar sesión.`
          );
        },
        error: (err: HttpErrorResponse) => this.fail(this.registerMessageFor(err)),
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

  private registerMessageFor(err: HttpErrorResponse): string {
    if (err.status === 0) {
      return 'No es posible crear la cuenta: no hay conexión con el servidor.';
    }
    if (err.status === 400 || err.status === 409 || err.status === 503) {
      return err.error?.message ?? 'No fue posible crear la cuenta. Revisa los datos.';
    }
    return 'Ocurrió un error inesperado. Intenta de nuevo.';
  }
}
