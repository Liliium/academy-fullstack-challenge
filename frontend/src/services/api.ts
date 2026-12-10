import type { Branch, QuizAnswer, QuizDetail, QuizResultRow, QuizSummary, UserProfile } from '../types/quiz';

const errorsByStatus: Record<number, string> = {
  400: 'Revisa los datos de la solicitud.',
  401: 'Selecciona un perfil válido para continuar.',
  403: 'Tu perfil no tiene acceso a esta operación.',
  409: 'Los datos cambiaron. Consulta el estado actual antes de volver a intentarlo.',
  422: 'Todavía no se cumplen los requisitos de esta operación.',
};

export class HttpError extends Error {
  readonly status: number;
  constructor(status: number, message: string) {
    super(message);
    this.status = status;
  }
}

export function errorMessage(error: unknown) {
  return error instanceof Error ? error.message : 'No se pudo completar la operación.';
}

export async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(path, init);
  if (!response.ok) {
    const body: unknown = await response.json().catch(() => null);
    const hasMessage = body && typeof body === 'object' && 'message' in body && typeof body.message === 'string';
    const message = hasMessage ? String(body.message) : errorsByStatus[response.status] ?? 'No se pudo completar la solicitud.';
    throw new HttpError(response.status, `${response.status} · ${message}`);
  }
  if (response.status === 204) return undefined as T;
  return response.json();
}

export const fetchUsers = () => request<UserProfile[]>('/api/directory/users');
export const fetchBranches = () => request<Branch[]>('/api/directory/branches');
export const fetchQuizzes = () => request<QuizSummary[]>('/api/quizzes');

export function fetchQuizDetail(quizId: number, userId: number) {
  return request<QuizDetail>(`/api/quizzes/${quizId}`, { headers: { 'X-User-Id': String(userId) } });
}

export function submitQuizAnswers(quizId: number, userId: number, answers: QuizAnswer[]) {
  return request<{ id: number; message: string }>(`/api/quizzes/${quizId}/submit`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json', 'X-User-Id': String(userId) },
    body: JSON.stringify({ answers }),
  });
}

export function fetchQuizResults(quizId: number, userId: number, branchId?: number) {
  const filter = branchId ? `?branchId=${branchId}` : '';
  return request<QuizResultRow[]>(`/api/quizzes/${quizId}/results${filter}`, {
    headers: { 'X-User-Id': String(userId) },
  });
}
