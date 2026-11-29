import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { API_URL } from './api.config';
import { AttendanceItem, AttendanceRecord, QrResponse, StudentProfile } from './models';

@Injectable({ providedIn: 'root' })
export class AttendanceService {
  private readonly http = inject(HttpClient);

  getMyQr(): Observable<QrResponse> {
    return this.http.get<QrResponse>(`${API_URL}/api/v1/qr`);
  }

  // Datos escolares del alumno con sesión iniciada.
  getMyProfile(): Observable<StudentProfile> {
    return this.http.get<StudentProfile>(`${API_URL}/api/v1/me/profile`);
  }

  // Devuelve los movimientos del alumno (últimos 30 días), del más reciente al más antiguo.
  getMyHistory(): Observable<AttendanceItem[]> {
    return this.http
      .get<AttendanceRecord[]>(`${API_URL}/api/v1/attendance/my-history`)
      .pipe(
        map((records) =>
          records
            .map((r) => ({ ...r, scanDate: this.parseUtc(r.scanDateTime) }))
            .sort((a, b) => b.scanDate.getTime() - a.scanDate.getTime())
        )
      );
  }

  // El backend guarda en UTC; si la fecha llega sin zona, se interpreta como UTC.
  private parseUtc(value: string): Date {
    const hasZone = /([zZ]|[+-]\d{2}:\d{2})$/.test(value);
    return new Date(hasZone ? value : `${value}Z`);
  }
}
