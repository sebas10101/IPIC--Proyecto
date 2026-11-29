import { Injectable, OnDestroy, inject, signal } from '@angular/core';
import { LectorApiService } from './lector-api.service';
import { scanFailure } from './lector-feedback';
import { ScanResult } from './lector.models';

const RESULT_MS = 5000;
const MAX_RECENT = 8;

// Estado del lector. Se provee en el shell: se destruye al cerrar sesión.
@Injectable()
export class LectorStore implements OnDestroy {
  private readonly api = inject(LectorApiService);
  private clearTimer?: ReturnType<typeof setTimeout>;

  readonly busy = signal(false);
  readonly result = signal<ScanResult | null>(null);
  readonly recent = signal<ScanResult[]>([]);
  // null = aún sin saber; true/false = resultado del último heartbeat.
  readonly readerOnline = signal<boolean | null>(null);

  scan(qrToken: string): void {
    if (this.busy()) return;
    this.busy.set(true);

    this.api.validate(qrToken).subscribe({
      next: (res) =>
        this.show({
          status: res.success ? 'ok' : 'denied',
          message: res.message,
          studentName: res.studentName,
          movement: res.type,
          at: new Date(),
        }),
      error: (err: unknown) => {
        const failure = scanFailure(err);
        this.show({
          status: failure.offline ? 'offline' : 'denied',
          message: failure.message,
          studentName: null,
          movement: null,
          at: new Date(),
        });
      },
    });
  }

  heartbeat(): void {
    this.api.heartbeat().subscribe({
      next: () => this.readerOnline.set(true),
      error: () => this.readerOnline.set(false),
    });
  }

  ngOnDestroy(): void {
    clearTimeout(this.clearTimer);
  }

  private show(result: ScanResult): void {
    this.busy.set(false);
    this.result.set(result);
    // Un fallo de conexión no registró nada: no se agrega a la lista de lecturas recientes.
    if (result.status !== 'offline') {
      this.recent.update((list) => [result, ...list].slice(0, MAX_RECENT));
    }
    clearTimeout(this.clearTimer);
    this.clearTimer = setTimeout(() => this.result.set(null), RESULT_MS);
  }
}
