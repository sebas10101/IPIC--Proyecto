import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import * as QRCode from 'qrcode';
import { AttendanceService } from '../../core/attendance.service';
import { QrResponse } from '../../core/models';
import { AlumnoStore } from './alumno.store';

@Component({
  selector: 'app-alumno-credencial',
  standalone: true,
  template: `
    <section class="panel">
      <div class="panel-head">
        <h2>Mi credencial digital</h2>
        <span class="panel-note">Información de identificación escolar</span>
      </div>

      <div class="cred-grid">
        <article class="cred-card">
          <div class="cred-top">
            <strong>IPIC</strong>
            <span>Control de acceso</span>
          </div>
          <div class="avatar">{{ store.iniciales() }}</div>
          <h3 class="cred-name">{{ store.perfil().nombre }}</h3>
          <p class="cred-id">{{ store.perfil().usuario }}</p>

          <dl class="cred-data">
            <dt>Matrícula</dt>
            <dd>{{ store.perfil().matricula ?? 'No disponible' }}</dd>
            <dt>Especialidad</dt>
            <dd>{{ store.perfil().especialidad ?? 'No disponible' }}</dd>
            <dt>Semestre</dt>
            <dd>{{ store.perfil().semestre ?? 'No disponible' }}</dd>
            <dt>Grupo</dt>
            <dd>{{ store.perfil().grupo ?? 'No disponible' }}</dd>
            <dt>Estado</dt>
            <dd>{{ store.estado().label }}</dd>
          </dl>
        </article>

        <article class="cred-card qr-side">
          <div class="qr-box">
            @if (qrLoading()) {
              <p class="qr-msg">Generando código...</p>
            } @else if (qrError()) {
              <p class="qr-msg qr-msg-error" role="alert">{{ qrError() }}</p>
            } @else if (qrImage()) {
              <img [src]="qrImage()" width="240" height="240" alt="Código QR de entrada y salida" />
            }
          </div>

          <h3 class="qr-title">Código de acceso</h3>
          <p class="qr-text">
            Muestra este código en el lector de la puerta para registrar tu entrada o salida.
          </p>
        </article>
      </div>
    </section>
  `,
})
export class CredencialComponent implements OnInit, OnDestroy {
  protected readonly store = inject(AlumnoStore);
  private readonly attendance = inject(AttendanceService);

  readonly qrImage = signal<string | null>(null);
  readonly qrLoading = signal(false);
  readonly qrError = signal('');

  private destroyed = false;

  // El QR es fijo: se pide una sola vez al abrir la pantalla.
  ngOnInit(): void {
    this.loadQr();
  }

  ngOnDestroy(): void {
    this.destroyed = true;
  }

  private loadQr(): void {
    this.qrLoading.set(true);
    this.qrError.set('');

    this.attendance.getMyQr().subscribe({
      next: (res) => void this.renderQr(res),
      error: (err: HttpErrorResponse) => {
        this.qrLoading.set(false);
        this.qrImage.set(null);
        this.qrError.set(
          err.status === 0
            ? 'No hay conexión con el servidor. Intenta de nuevo en unos momentos.'
            : 'No se pudo generar el código QR. Intenta de nuevo.'
        );
      },
    });
  }

  private async renderQr(res: QrResponse): Promise<void> {
    try {
      const image = await QRCode.toDataURL(res.qrToken, { width: 240, margin: 1 });
      if (this.destroyed) return;
      this.qrImage.set(image);
    } catch {
      this.qrError.set('No se pudo dibujar el código QR. Intenta de nuevo.');
    } finally {
      this.qrLoading.set(false);
    }
  }
}