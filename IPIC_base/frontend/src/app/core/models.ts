export interface LoginResponse {
  token: string;
  role?: string;
  fullName?: string;
}

export interface Session {
  token: string;
  role: string;
  fullName: string;
  username: string;
}

export interface AttendanceRecord {
  studentId: string;
  studentName: string;
  type: 'Entry' | 'Exit';
  scanDateTime: string;
}

export interface AttendanceItem extends AttendanceRecord {
  scanDate: Date;
}

export interface ReaderStatus {
  connected: boolean;
  deviceName: string | null;
  lastSeenUtc: string | null;
  message: string;
}

export interface SpecialtyStat {
  specialty: string;
  total: number;
  present: number;
}

// Respuesta de GET /api/v1/dashboard para Administrativo y Directivo.
export interface DashboardData {
  role: string;
  date: string;
  totalActiveStudents: number;
  presentToday: number;
  insideNow: number;
  exitedToday: number;
  lateToday: number;
  absentToday: number;
  absencesFinal: boolean;
  hasData: boolean;
  message: string | null;
  reader: ReaderStatus;
  bySpecialty: SpecialtyStat[];
}
