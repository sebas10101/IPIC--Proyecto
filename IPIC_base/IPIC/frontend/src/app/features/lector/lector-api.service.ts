import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from '../../core/api.config';
import { ValidateResponse } from './lector.models';

// Capa de acceso a datos del lector de QR: solo arma las peticiones HTTP.
@Injectable({ providedIn: 'root' })
export class LectorApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${API_URL}/api/v1`;

  // Registra la entrada o salida del alumno dueño del QR.
  validate(qrToken: string): Observable<ValidateResponse> {
    return this.http.post<ValidateResponse>(`${this.base}/attendance/validate`, { qrToken });
  }

  // Señal de vida: el backend considera caído al lector si pasan más de 60 s sin ella.
  heartbeat(): Observable<unknown> {
    return this.http.post(`${this.base}/scanner/heartbeat`, {});
  }
}
