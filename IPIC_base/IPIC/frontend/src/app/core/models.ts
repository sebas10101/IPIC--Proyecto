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

export interface QrResponse {
  qrToken: string;
  expiresInSeconds: number;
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

export interface StudentProfile {
  studentId: string;
  matricula: string;
  fullName: string;
  username: string;
  specialty: string;
  semester: number;
  group: string;
  status: string;
  tutorPhone: string | null;
  institutionalEmail: string | null;
}

export interface RegisterRequest {
  fullName: string;
  username: string;
  password: string;
  specialty: string;
  semester: number;
  group: string;
  tutorPhone: string;
  institutionalEmail: string;
}

export interface RegisteredStudent {
  matricula: string;
  fullName: string;
  username: string;
  specialty: string;
  semester: number;
  group: string;
}
