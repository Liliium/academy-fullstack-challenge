export interface CourseSummary {
  id: number;
  title: string;
  description: string;
  lessonCount: number;
  completedLessons: number;
  progressPercent: number;
}

export interface Lesson {
  id: number;
  title: string;
  content: string;
  order: number;
  completed: boolean;
  locked: boolean;
}

export interface Certificate {
  folio: string;
  issuedAt: string;
}

export interface CourseDetail extends CourseSummary {
  passingScore: number;
  attemptsRemaining: number;
  lastScore: number | null;
  certificate: Certificate | null;
  lessons: Lesson[];
}

export interface AttemptResult {
  score: number;
  passed: boolean;
  attemptsRemaining: number;
  certificate: Certificate | null;
}

export type ComplianceStatus = 'Pendiente' | 'En progreso' | 'Aprobado' | 'Reprobado';

export interface ComplianceRow {
  userId: number;
  userName: string;
  branchId: number;
  branchName: string;
  courseId: number;
  courseTitle: string;
  status: ComplianceStatus;
  score: number | null;
}

export interface ComplianceReport {
  totalEmployees: number;
  completionPercent: number;
  averageScore: number | null;
  rows: ComplianceRow[];
}
