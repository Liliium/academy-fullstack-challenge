import { Branch, QuizDetail, QuizResultRow, QuizSummary, UserProfile } from '../types/quiz';

const API_BASE = 'http://localhost:5000';

export async function fetchUsers(): Promise<UserProfile[]> {
  const res = await fetch(`${API_BASE}/api/directory/users`);
  if (!res.ok) throw new Error('Error al cargar usuarios');
  return res.json();
}

export async function fetchBranches(): Promise<Branch[]> {
  const res = await fetch(`${API_BASE}/api/directory/branches`);
  if (!res.ok) throw new Error('Error al cargar sucursales');
  return res.json();
}

export async function fetchQuizzes(): Promise<QuizSummary[]> {
  const res = await fetch(`${API_BASE}/api/quizzes`);
  if (!res.ok) throw new Error('Error al cargar cuestionarios');
  return res.json();
}

export async function fetchQuizDetail(quizId: number): Promise<QuizDetail> {
  const res = await fetch(`${API_BASE}/api/quizzes/${quizId}`);
  if (!res.ok) throw new Error('Error al cargar detalle del cuestionario');
  return res.json();
}

export async function submitQuizAnswers(
  quizId: number,
  userId: number,
  answers: { questionId: number; selectedOptionId: number }[]
): Promise<{ id: number; message: string }> {
  const res = await fetch(`${API_BASE}/api/quizzes/${quizId}/submit`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      'X-User-Id': String(userId),
    },
    body: JSON.stringify({ answers }),
  });

  if (!res.ok) {
    throw new Error('Error al enviar respuestas');
  }
  return res.json();
}

export async function fetchQuizResults(
  quizId: number,
  userId: number,
  branchId?: number
): Promise<QuizResultRow[]> {
  const query = branchId ? `?branchId=${branchId}` : '';
  const res = await fetch(`${API_BASE}/api/quizzes/${quizId}/results${query}`, {
    headers: {
      'X-User-Id': String(userId),
    },
  });
  if (!res.ok) throw new Error('Error al cargar resultados');
  return res.json();
}
