import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from './api.config';
import { DashboardData, ReaderStatus } from './models';

// Peticiones de los paneles de Administrativo, Directivo y del lector.
@Injectable({ providedIn: 'root' })
export class PanelApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${API_URL}/api/v1`;

  // Indicadores generales (historia 03): el backend decide el panel según el rol del token.
  staffDashboard(): Observable<DashboardData> {
    return this.http.get<DashboardData>(`${this.base}/dashboard`);
  }

  // Herramienta del administrativo para probar la historia 01, escenario 4 (solo en desarrollo).
  simulateDatabaseOutage(down: boolean): Observable<{ database: string }> {
    return this.http.post<{ database: string }>(`${this.base}/system/simulate-db-outage`, {}, { params: { down } });
  }

  // Señal de vida del lector: el backend lo da por desconectado tras 60 s sin ella.
  heartbeat(): Observable<ReaderStatus> {
    return this.http.post<ReaderStatus>(`${this.base}/scanner/heartbeat`, {});
  }
}
