import { Component, ElementRef, NgZone, OnDestroy, afterNextRender, inject, input, output, signal, viewChild } from '@angular/core';
import jsQR from 'jsqr';

const SCAN_INTERVAL_MS = 150;
// Un mismo QR no se vuelve a emitir hasta que deje de verse este tiempo (evita alternar Entrada/Salida).
const REARM_MS = 2000;
const MAX_WIDTH = 1280;

type CameraState = 'starting' | 'ready' | 'error';

// Lee códigos QR con la cámara del equipo. Solo emite el texto leído; no conoce el backend.
@Component({
  selector: 'app-qr-camera',
  standalone: true,
  template: `
    <div class="cam-frame">
      <video #video class="cam-video" playsinline muted></video>
      @if (state() === 'ready') {
        <div class="cam-guide" aria-hidden="true"></div>
      }
      @if (state() === 'starting') {
        <p class="cam-msg">Activando cámara...</p>
      }
      @if (state() === 'error') {
        <div class="cam-msg cam-msg-error" role="alert">
          <p>{{ error() }}</p>
          <button type="button" class="btn-ghost" (click)="start()">Reintentar</button>
        </div>
      }
    </div>
  `,
})
export class QrCameraComponent implements OnDestroy {
  private readonly zone = inject(NgZone);
  private readonly video = viewChild.required<ElementRef<HTMLVideoElement>>('video');

  // Mientras está en pausa (por ejemplo, validando un QR) no se lee ningún cuadro.
  readonly paused = input(false);
  readonly detected = output<string>();

  protected readonly state = signal<CameraState>('starting');
  protected readonly error = signal('');

  private readonly canvas = document.createElement('canvas');
  private readonly ctx = this.canvas.getContext('2d', { willReadFrequently: true });
  private stream?: MediaStream;
  private timer?: ReturnType<typeof setInterval>;
  private destroyed = false;
  private last = '';
  private lastSeen = 0;

  constructor() {
    afterNextRender(() => void this.start());
  }

  async start(): Promise<void> {
    this.stop();
    this.state.set('starting');
    this.error.set('');

    if (!navigator.mediaDevices?.getUserMedia) {
      this.fail('Este navegador no permite usar la cámara. Abre el sistema desde localhost o con HTTPS.');
      return;
    }

    try {
      const stream = await navigator.mediaDevices.getUserMedia({
        video: { facingMode: 'environment', width: { ideal: 1280 }, height: { ideal: 720 } },
        audio: false,
      });
      if (this.destroyed) {
        stream.getTracks().forEach((t) => t.stop());
        return;
      }
      this.stream = stream;

      const video = this.video().nativeElement;
      video.srcObject = stream;
      await video.play();

      this.state.set('ready');
      // La lectura corre fuera de Angular para no disparar detección de cambios en cada cuadro.
      this.zone.runOutsideAngular(() => {
        this.timer = setInterval(() => this.tick(), SCAN_INTERVAL_MS);
      });
    } catch (err) {
      this.fail(this.cameraMessage(err));
    }
  }

  ngOnDestroy(): void {
    this.destroyed = true;
    this.stop();
  }

  private tick(): void {
    const video = this.video().nativeElement;
    if (!this.ctx || this.paused() || video.readyState < video.HAVE_ENOUGH_DATA || !video.videoWidth) return;

    const scale = Math.min(1, MAX_WIDTH / video.videoWidth);
    const width = Math.round(video.videoWidth * scale);
    const height = Math.round(video.videoHeight * scale);
    if (this.canvas.width !== width) this.canvas.width = width;
    if (this.canvas.height !== height) this.canvas.height = height;

    this.ctx.drawImage(video, 0, 0, width, height);
    const image = this.ctx.getImageData(0, 0, width, height);
    const code = jsQR(image.data, width, height, { inversionAttempts: 'dontInvert' });
    const text = code?.data.trim() ?? '';
    const now = Date.now();

    if (!text) {
      if (this.last && now - this.lastSeen >= REARM_MS) this.last = '';
      return;
    }

    this.lastSeen = now;
    if (text === this.last) return;

    this.last = text;
    this.zone.run(() => this.detected.emit(text));
  }

  private stop(): void {
    if (this.timer) clearInterval(this.timer);
    this.timer = undefined;
    this.stream?.getTracks().forEach((t) => t.stop());
    this.stream = undefined;
    this.last = '';
  }

  private fail(message: string): void {
    this.state.set('error');
    this.error.set(message);
  }

  private cameraMessage(err: unknown): string {
    switch (err instanceof DOMException ? err.name : '') {
      case 'NotAllowedError':
      case 'SecurityError':
        return 'Permiso de cámara denegado. Permítelo desde el candado de la barra de direcciones y pulsa Reintentar.';
      case 'NotFoundError':
      case 'OverconstrainedError':
        return 'No se encontró ninguna cámara conectada.';
      case 'NotReadableError':
        return 'La cámara está en uso por otra aplicación. Ciérrala y pulsa Reintentar.';
      default:
        return 'No fue posible activar la cámara. Pulsa Reintentar.';
    }
  }
}
