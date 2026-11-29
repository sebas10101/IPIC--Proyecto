import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { API_URL } from '../../core/api.config';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AdminApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${API_URL}/api/v1`;

  dashboard(): Observable<any> { return this.http.get(`${this.base}/dashboard`); }
  students(filters: Record<string, string | number | null>): Observable<any> {
    let params = new HttpParams();
    Object.entries(filters).forEach(([key, value]) => { if (value !== null && value !== '') params = params.set(key, String(value)); });
    return this.http.get(`${this.base}/students`, { params });
  }
  studentFilters(): Observable<any> { return this.http.get(`${this.base}/students/filters`); }
  incidents(status = ''): Observable<any> {
    let params = new HttpParams();
    if (status) params = params.set('status', status);
    return this.http.get(`${this.base}/incidents`, { params });
  }
  resolveIncident(id: string, note: string): Observable<any> {
    return this.http.post(`${this.base}/incidents/${encodeURIComponent(id)}/resolve`, { note });
  }
  movements(date = ''): Observable<any> {
    let params = new HttpParams();
    if (date) params = params.set('date', date);
    return this.http.get(`${this.base}/attendance/by-day`, { params });
  }
  manualAttendance(body: { matricula: string; type: string; reason: string }): Observable<any> {
    return this.http.post(`${this.base}/attendance/manual`, body);
  }
}
