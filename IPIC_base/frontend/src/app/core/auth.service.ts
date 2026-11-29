import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, map } from 'rxjs';
import { API_URL } from './api.config';
import { LoginResponse, RegisterRequest, RegisteredStudent, Session } from './models';

const STORAGE_KEY = 'ipic_session';
const ROLE_CLAIMS = ['role', 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
const NAME_CLAIMS = ['unique_name', 'http://schemas.microsoft.com/ws/2008/06/identity/claims/name'];

type JwtPayload = Record<string, unknown>;

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  private readonly _session = signal<Session | null>(this.restore());

  readonly session = this._session.asReadonly();
  readonly token = computed(() => this._session()?.token ?? null);
  readonly role = computed(() => this._session()?.role ?? null);
  readonly fullName = computed(() => this._session()?.fullName ?? '');

  // Solo valida con el backend; la sesión se guarda con startSession().
  // El perfil (rol) lo determina la cuenta en la base de datos: ya no se pide en el formulario.
  login(username: string, password: string): Observable<Session> {
    return this.http
      .post<LoginResponse>(`${API_URL}/api/Auth/login`, { username, password })
      .pipe(
        map((res) => {
          const payload = this.decode(res.token);
          return {
            token: res.token,
            role: res.role ?? this.claim(payload, ROLE_CLAIMS),
            fullName: res.fullName ?? (this.claim(payload, NAME_CLAIMS) || username),
            username,
          } satisfies Session;
        })
      );
  }

  // Registro público de un alumno nuevo (crea el alumno y su cuenta).
  register(body: RegisterRequest): Observable<RegisteredStudent> {
    return this.http.post<RegisteredStudent>(`${API_URL}/api/Auth/register`, body);
  }

  startSession(session: Session): void {
    this._session.set(session);
    try {
      sessionStorage.setItem(STORAGE_KEY, JSON.stringify(session));
    } catch {
      // Si el navegador bloquea el almacenamiento, la sesión vive solo en memoria.
    }
  }

  isAuthenticated(): boolean {
    const session = this._session();
    if (!session) return false;
    if (this.isExpired(session.token)) {
      this.clearSession();
      return false;
    }
    return true;
  }

  // Cierre de sesión seguro: se invalida el token en el servidor y se borran los datos temporales.
  // replaceUrl evita que el botón Atrás regrese a una vista protegida (además del guard de rutas).
  logout(): void {
    const token = this.token();
    this.clearSession();
    this.router.navigate(['/login'], { replaceUrl: true });

    if (token) {
      // El token se manda a mano porque la sesión local ya se limpió. Si falla, igual expira solo.
      this.http
        .post(`${API_URL}/api/Auth/logout`, {}, { headers: { Authorization: `Bearer ${token}` } })
        .subscribe({ error: () => undefined });
    }
  }

  expireSession(): void {
    this.clearSession();
    this.router.navigate(['/login'], { queryParams: { expired: 1 }, replaceUrl: true });
  }

  clearSession(): void {
    this._session.set(null);
    try {
      sessionStorage.removeItem(STORAGE_KEY);
    } catch {
      // Sin acceso al almacenamiento: nada que borrar.
    }
  }

  private restore(): Session | null {
    try {
      const raw = sessionStorage.getItem(STORAGE_KEY);
      if (!raw) return null;
      const session = JSON.parse(raw) as Session;
      if (this.isExpired(session.token)) {
        sessionStorage.removeItem(STORAGE_KEY);
        return null;
      }
      return session;
    } catch {
      return null;
    }
  }

  private isExpired(token: string): boolean {
    const exp = this.decode(token)?.['exp'];
    return typeof exp === 'number' && exp * 1000 <= Date.now();
  }

  private claim(payload: JwtPayload | null, keys: string[]): string {
    if (!payload) return '';
    for (const key of keys) {
      const value = payload[key];
      if (typeof value === 'string') return value;
      if (Array.isArray(value) && typeof value[0] === 'string') return value[0];
    }
    return '';
  }

  private decode(token: string): JwtPayload | null {
    try {
      const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
      const padded = base64.padEnd(base64.length + ((4 - (base64.length % 4)) % 4), '=');
      const bytes = Uint8Array.from(atob(padded), (c) => c.charCodeAt(0));
      return JSON.parse(new TextDecoder().decode(bytes)) as JwtPayload;
    } catch {
      return null;
    }
  }
}
