import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from '../../core/api.config';
import {
  AttendanceReport,
  DashboardData,
  ExecutiveOverview,
  ExportFormat,
  IncidentList,
  ReportFilters,
} from './directivo.models';

// Capa de acceso a datos del panel directivo: solo arma las peticiones HTTP.
@Injectable({ providedIn: 'root' })
export class DirectivoApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${API_URL}/api/v1`;

  dashboard(): Observable<DashboardData> {
    return this.http.get<DashboardData>(`${this.base}/dashboard`);
  }

  overview(): Observable<ExecutiveOverview> {
    return this.http.get<ExecutiveOverview>(`${this.base}/executive/overview`);
  }

  incidents(status: string): Observable<IncidentList> {
    return this.http.get<IncidentList>(`${this.base}/incidents`, { params: this.params({ status }) });
  }

  attendanceReport(filters: ReportFilters): Observable<AttendanceReport> {
    return this.http.get<AttendanceReport>(`${this.base}/reports/attendance`, { params: this.reportParams(filters) });
  }

  exportReport(format: ExportFormat, filters: ReportFilters): Observable<Blob> {
    return this.http.get(`${this.base}/reports/attendance/export`, {
      params: this.reportParams(filters).set('format', format),
      responseType: 'blob',
    });
  }

  private reportParams(filters: ReportFilters): HttpParams {
    return this.params({
      from: filters.from,
      to: filters.to,
      specialty: filters.specialty,
      semester: filters.semester,
    });
  }

  private params(values: Record<string, string>): HttpParams {
    let params = new HttpParams();
    for (const [key, value] of Object.entries(values)) {
      if (value) params = params.set(key, value);
    }
    return params;
  }
}
