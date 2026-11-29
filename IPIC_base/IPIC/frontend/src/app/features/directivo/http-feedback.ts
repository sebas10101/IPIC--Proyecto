import { HttpErrorResponse } from '@angular/common/http';

const NO_CONNECTION =
  'No hay conexión con el servidor o con la base de datos institucional. No se muestran datos; intenta de nuevo.';
const GENERIC = 'No fue posible consultar la información. Intenta de nuevo.';

interface ApiError {
  message?: string;
}

export function errorMessage(err: unknown): string {
  if (!(err instanceof HttpErrorResponse)) return GENERIC;
  if (err.status === 0 || err.status === 503) return NO_CONNECTION;
  const body = err.error as ApiError | null;
  return body?.message ?? GENERIC;
}

// Cuando la petición pide un Blob, el cuerpo del error también llega como Blob: hay que leerlo.
export async function blobErrorMessage(err: unknown): Promise<string> {
  if (err instanceof HttpErrorResponse && err.error instanceof Blob) {
    try {
      const body = JSON.parse(await err.error.text()) as ApiError;
      if (body.message) return body.message;
    } catch {
      // El cuerpo no era JSON: se usa el mensaje genérico.
    }
  }
  return errorMessage(err);
}

export function downloadBlob(blob: Blob, fileName: string): void {
  const url = URL.createObjectURL(blob);
  const link = document.createElement('a');
  link.href = url;
  link.download = fileName;
  link.click();
  URL.revokeObjectURL(url);
}
