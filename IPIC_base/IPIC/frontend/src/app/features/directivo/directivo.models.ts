// Tipos de las respuestas del backend que usa el panel directivo.

export interface ReaderStatus {
  connected: boolean;
}

export interface SpecialtyStat {
  specialty: string;
  total: number;
  present: number;
}

export interface DailyStat {
  date: string;
  entries: number;
  exits: number;
  lates: number;
  absences: number;
}

export interface DashboardData {
  date: string;
  totalActiveStudents: number;
  presentToday: number;
  insideNow: number;
  exitedToday: number;
  lateToday: number;
  absentToday: number;
  pendingIncidents: number;
  hasData: boolean;
  message: string | null;
  reader: ReaderStatus;
  bySpecialty: SpecialtyStat[];
  trend: DailyStat[];
}

export type DayState = 'Incidencia' | 'Tarde' | 'Dentro' | 'Fuera' | 'SinRegistro';

export interface SemesterOverview {
  semester: number;
  total: number;
  lates: number;
  incidents: number;
}

export interface StudentDayStatus {
  studentId: string;
  matricula: string;
  fullName: string;
  specialty: string;
  semester: number;
  state: DayState;
}

export interface PriorityCase {
  incidentId: string;
  matricula: string;
  studentName: string;
  specialty: string;
  semester: number;
  type: string;
  reason: string;
  level: 'Alta' | 'Media' | 'Baja';
}

export interface ExecutiveOverview {
  date: string;
  hasData: boolean;
  message: string | null;
  punctualityPercent: number | null;
  completeRecordsPercent: number | null;
  bySemester: SemesterOverview[];
  students: StudentDayStatus[];
  priority: PriorityCase[];
}

export interface Incident {
  id: string;
  type: string;
  severity: 'Alta' | 'Media' | 'Baja';
  matricula: string;
  studentName: string;
  specialty: string;
  semester: number;
  date: string;
  description: string;
  status: string;
}

export interface IncidentList {
  total: number;
  pending: number;
  message: string | null;
  items: Incident[];
}

export interface ReportFilters {
  from: string;
  to: string;
  specialty: string;
  semester: string;
}

export interface ReportGroup {
  label: string;
  students: number;
  presences: number;
  lates: number;
  absences: number;
  attendancePercent: number;
}

export interface DailyReport {
  date: string;
  present: number;
  lates: number;
  absences: number;
}

export interface StudentReportRow {
  matricula: string;
  studentName: string;
  specialty: string;
  semester: number;
  daysPresent: number;
  lates: number;
  absences: number;
  attendancePercent: number;
}

export interface AttendanceReport {
  from: string;
  to: string;
  message: string | null;
  summary: {
    schoolDays: number;
    totalStudents: number;
    presences: number;
    lates: number;
    absences: number;
    manualRecords: number;
    attendancePercent: number;
  };
  daily: DailyReport[];
  bySpecialty: ReportGroup[];
  bySemester: ReportGroup[];
  students: StudentReportRow[];
}

// Solo se permite exportar en PDF o Excel.
export type ExportFormat = 'pdf' | 'xlsx';

export const STATE_LABELS: Record<DayState, string> = {
  Incidencia: 'Incidencia',
  Tarde: 'Tarde',
  Dentro: 'Dentro',
  Fuera: 'Fuera',
  SinRegistro: 'Sin registro',
};

export const INCIDENT_TYPE_LABELS: Record<string, string> = {
  RetardosFrecuentes: 'Retardos frecuentes',
  Ausencia: 'Ausencia',
  RegistroInusual: 'Registro inusual',
};
