import { DatePipe } from '@angular/common';
import { Component, effect, inject, signal } from '@angular/core';
import { QrCameraComponent } from './qr-camera.component';
import { LectorStore } from './lector.store';
import { ScanResult } from './lector.models';

@Component({
  selector: 'app-lector-page',
  standalone: true,
  imports: [DatePipe, QrCameraComponent],
  template: `
    <div class="lector-grid">
      <section class="panel">
        <div class="panel-head">
          <div>
            <h2>Cámara</h2>
            <p class="panel-note">Muestra el código QR del alumno frente a la cámara.</p>
          </div>
          <button type="button" class="btn-ghost" (click)="toggleSound()">
            Sonido {{ sound() ? 'activado' : 'desactivado' }}
          </button>
        </div>
        <app-qr-camera [paused]="store.busy()" (detected)="store.scan($event)" />
      </section>

      <section class="panel" aria-live="polite">
        <div class="panel-head">
          <h2>Último escaneo</h2>
          <div class="reader-state">
            <span class="reader-dot" [class.reader-dot-off]="store.readerOnline() === false"></span>
            <div>
              <small>Lector</small>
              <strong>{{ readerLabel() }}</strong>
            </div>
          </div>
        </div>

        @if (store.result(); as r) {
          <div class="scan-card" [class.scan-ok]="r.status === 'ok'" [class.scan-denied]="r.status === 'denied'" [class.scan-offline]="r.status === 'offline'">
            <h3>{{ headline(r) }}</h3>
            @if (r.status === 'ok') {
              <p class="scan-name">{{ r.studentName }}</p>
            } @else {
              <p class="scan-detail">{{ detail(r) }}</p>
            }
          </div>
        } @else {
          <p class="scan-idle">{{ store.busy() ? 'Validando código...' : 'Listo para escanear.' }}</p>
        }
      </section>
    </div>

    <section class="panel">
      <div class="panel-head"><h2>Lecturas recientes</h2></div>
      <div class="table-scroll">
        <table class="hist">
          <thead><tr><th>Hora</th><th>Alumno</th><th>Resultado</th></tr></thead>
          <tbody>
            @for (r of store.recent(); track $index) {
              <tr>
                <td>{{ r.at | date: 'HH:mm:ss' }}</td>
                <td>{{ r.studentName ?? '—' }}</td>
                <td>
                  @if (r.status === 'ok') {
                    <span class="tag" [class.tag-in]="r.movement === 'Entry'" [class.tag-out]="r.movement !== 'Entry'">
                      {{ r.movement === 'Entry' ? 'Entrada' : 'Salida' }}
                    </span>
                  } @else {
                    <span class="tag tag-denied">Denegado</span>
                  }
                </td>
              </tr>
            } @empty {
              <tr><td colspan="3" class="empty">Aún no hay lecturas en esta sesión.</td></tr>
            }
          </tbody>
        </table>
      </div>
    </section>
  `,
})
export class LectorPageComponent {
  protected readonly store = inject(LectorStore);
  protected readonly sound = signal(true);
  private audio?: AudioContext;

  constructor() {
    effect(() => {
      const result = this.store.result();
      if (result) this.beep(result.status === 'ok');
    });
  }

  protected readerLabel(): string {
    const online = this.store.readerOnline();
    return online === null ? 'Conectando...' : online ? 'Conectado' : 'Sin conexión';
  }

  protected headline(r: ScanResult): string {
    if (r.status === 'ok') return r.movement === 'Entry' ? 'Entrada registrada' : 'Salida registrada';
    return r.status === 'offline' ? 'Sin conexión' : 'Acceso denegado';
  }

  // El backend antepone "Acceso Denegado:" a sus rechazos; el título ya lo dice.
  protected detail(r: ScanResult): string {
    return r.message.replace(/^Acceso Denegado:\s*/i, '');
  }

  // Al pulsar el botón el navegador permite iniciar el audio, que antes puede estar bloqueado.
  protected toggleSound(): void {
    this.sound.update((v) => !v);
    if (this.sound()) this.beep(true);
  }

  private beep(ok: boolean): void {
    if (!this.sound()) return;
    try {
      this.audio ??= new AudioContext();
      void this.audio.resume();
      const oscillator = this.audio.createOscillator();
      const gain = this.audio.createGain();
      oscillator.type = ok ? 'sine' : 'square';
      oscillator.frequency.value = ok ? 880 : 220;
      gain.gain.value = 0.08;
      oscillator.connect(gain).connect(this.audio.destination);
      oscillator.start();
      oscillator.stop(this.audio.currentTime + (ok ? 0.12 : 0.35));
    } catch {
      // Sin audio disponible: el aviso visual basta.
    }
  }
}
