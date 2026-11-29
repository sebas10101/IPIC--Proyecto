// Respuesta de POST /api/v1/attendance/validate cuando el QR es aceptado.
export interface ValidateResponse {
  success: boolean;
  message: string;
  type: string | null; // "Entry" o "Exit"
  studentName: string | null;
  scanDateTime: string | null;
}

// ok = asistencia registrada, denied = el backend rechazó el QR, offline = no hubo respuesta.
export type ScanStatus = 'ok' | 'denied' | 'offline';

export interface ScanResult {
  status: ScanStatus;
  message: string;
  studentName: string | null;
  movement: string | null;
  at: Date;
}
