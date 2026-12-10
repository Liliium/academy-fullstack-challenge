import type { AttemptResult, ComplianceReport, CourseDetail, CourseSummary } from '../types/academy';
import type { QuizAnswer, QuizDetail } from '../types/quiz';
import { checkedResponse, request } from './api';

const base = '/api/academy/v1';
const headers = (userId: number) => ({ 'X-Intranet-Module': 'academy', 'X-User-Id': String(userId) });

export function courses(userId: number) {
  return request<CourseSummary[]>(`${base}/courses`, { headers: headers(userId) });
}

export function courseDetail(userId: number, courseId: number) {
  return request<CourseDetail>(`${base}/courses/${courseId}`, { headers: headers(userId) });
}

export async function completeLesson(userId: number, courseId: number, lessonId: number) {
  await checkedResponse(`${base}/courses/${courseId}/lessons/${lessonId}/complete`, {
    method: 'PUT', headers: headers(userId),
  });
}

export function courseExam(userId: number, courseId: number) {
  return request<QuizDetail>(`${base}/courses/${courseId}/exam`, { headers: headers(userId) });
}

export function submitAttempt(userId: number, courseId: number, answers: QuizAnswer[]) {
  return request<AttemptResult>(`${base}/courses/${courseId}/attempts`, {
    method: 'POST', headers: { ...headers(userId), 'Content-Type': 'application/json' }, body: JSON.stringify({ answers }),
  });
}

export function compliance(userId: number, branchId?: number) {
  const filter = branchId ? `?branchId=${branchId}` : '';
  return request<ComplianceReport>(`${base}/compliance${filter}`, { headers: headers(userId) });
}
