import { HttpErrorResponse } from '@angular/common/http';

const NO_CONNECTION =
  'No hay conexión con el servidor o con la base de datos. El escaneo no se registró; intenta de nuevo.';
const GENERIC = 'No fue posible validar el código. Intenta de nuevo.';

export interface ScanFailure {
  offline: boolean;
  message: string;
}

// Convierte el error HTTP del escaneo en un mensaje para mostrar en pantalla.
// Los rechazos de negocio (QR inválido, alumno inactivo, doble escaneo) traen su mensaje en el cuerpo.
export function scanFailure(err: unknown): ScanFailure {
  if (err instanceof HttpErrorResponse) {
    if (err.status === 0 || err.status === 503) return { offline: true, message: NO_CONNECTION };
    const body = err.error as { message?: string } | null;
    if (body?.message) return { offline: false, message: body.message };
  }
  return { offline: false, message: GENERIC };
}
