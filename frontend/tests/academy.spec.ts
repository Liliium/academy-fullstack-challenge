import { expect, test, type Page } from '@playwright/test';

const users = [
  { id: 1, fullName: 'Ana', role: 'AdminCorporativo', branchId: 1, branchName: 'Norte' },
  { id: 2, fullName: 'Luis', role: 'GerenteSucursal', branchId: 1, branchName: 'Norte' },
  { id: 4, fullName: 'Sofía', role: 'Colaborador', branchId: 1, branchName: 'Norte' },
];
const branches = [{ id: 1, name: 'Norte' }, { id: 2, name: 'Sur' }];
const course = { id: 1, title: 'Cuidado de prendas', description: 'Protocolos de atención.', lessonCount: 2 };
const certificate = { folio: 'AC-0001', issuedAt: '2026-12-10T12:00:00Z' };
const exam = { id: 2, title: 'Evaluación final', quizType: 'Exam', questions: [
  { id: 3, prompt: '¿Qué se revisa primero?', options: [{ id: 7, optionText: 'La etiqueta' }, { id: 8, optionText: 'La bolsa' }] },
] };

async function openAcademy(page: Page, userId: number) {
  await page.route('**/api/directory/users', route => route.fulfill({ json: users }));
  await page.route('**/api/directory/branches', route => route.fulfill({ json: branches }));
  await page.route('**/api/quizzes', route => route.fulfill({ json: [] }));
  await page.goto('/');
  await page.getByLabel('Perfil activo').selectOption(String(userId));
  await page.getByRole('button', { name: 'Corporate Academy' }).click();
}

test('el colaborador avanza en orden y recibe la constancia del servidor', async ({ page }) => {
  let completed = 0;
  let approved = false;
  let lastScore: number | null = null;
  let attemptsRemaining = 3;
  let examUnavailable = true;
  await page.route('**/api/academy/v1/**', route => {
    const req = route.request();
    expect(req.headers()['x-intranet-module']).toBe('academy');
    expect(req.headers()['x-user-id']).toBe('4');
    const path = new URL(req.url()).pathname;
    const summary = { ...course, completedLessons: completed, progressPercent: completed * 50 };
    if (path.endsWith('/courses')) return route.fulfill({ json: [summary] });
    if (path.endsWith('/courses/1')) return route.fulfill({ json: {
      ...summary, passingScore: 80, attemptsRemaining, lastScore,
      certificate: approved ? certificate : null,
      lessons: ['Recepción', 'Etiquetado'].map((title, i) => ({
        id: i + 1, title, content: `Contenido de ${title}`, order: i + 1,
        completed: i < completed, locked: i > completed,
      })),
    } });
    if (path.endsWith('/complete')) {
      expect(path).toContain(`/lessons/${completed + 1}/`);
      expect(req.method()).toBe('PUT');
      completed++;
      return route.fulfill({ status: 204 });
    }
    if (path.endsWith('/exam')) {
      if (!examUnavailable) return route.fulfill({ json: exam });
      return route.fulfill({ status: 503, json: { message: 'Servicio temporalmente detenido.' } });
    }
    expect(path).toContain('/attempts');
    const selectedOptionId = attemptsRemaining === 3 ? 8 : 7;
    expect(req.postDataJSON()).toEqual({ answers: [{ questionId: 3, selectedOptionId }] });
    approved = selectedOptionId === 7;
    lastScore = approved ? 100 : 0;
    attemptsRemaining--;
    return route.fulfill({ json: { score: lastScore, passed: approved, attemptsRemaining, certificate: approved ? certificate : null } });
  });
  await openAcademy(page, 4);
  await page.getByRole('button', { name: /Cuidado de prendas/ }).click();
  await expect(page.getByRole('button', { name: 'Presentar examen' })).toBeDisabled();
  await expect(page.getByText('Contenido de Etiquetado')).toHaveCount(0);
  await page.getByRole('button', { name: 'Completar lección' }).click();
  await expect(page.getByText('50%')).toBeVisible();
  await page.getByRole('button', { name: 'Completar lección' }).click();
  await page.getByRole('button', { name: 'Presentar examen' }).click();
  await expect(page.getByRole('alert')).toContainText('503');
  examUnavailable = false;
  await page.getByRole('button', { name: 'Reintentar' }).click();
  await page.getByRole('radio', { name: 'La bolsa' }).check();
  await page.getByRole('button', { name: 'Entregar examen' }).click();
  await expect(page.getByText('Examen reprobado · 0%.')).toBeVisible();
  await page.getByRole('button', { name: 'Presentar examen' }).click();
  await page.getByRole('radio', { name: 'La etiqueta' }).check();
  await page.getByRole('button', { name: 'Entregar examen' }).click();
  await expect(page.getByText('AC-0001')).toBeVisible();
  await expect(page.getByText('100%', { exact: true }).first()).toBeVisible();
});

test('el filtro de cumplimiento solo aparece al administrador', async ({ page }) => {
  await page.route('**/api/academy/v1/compliance*', route => {
    const id = route.request().headers()['x-user-id'];
    const branch = new URL(route.request().url()).searchParams.get('branchId');
    const userName = id === '2' ? 'Colaboradora del norte' : branch === '2' ? 'Colaborador del sur' : 'Todos los colaboradores';
    return route.fulfill({ json: { totalEmployees: 1, completionPercent: 50, averageScore: 80,
      rows: [{ userId: 4, userName, branchId: 1, branchName: 'Norte', courseId: 1, courseTitle: course.title, status: 'En progreso', score: 80 }] } });
  });
  await openAcademy(page, 2);
  await expect(page.getByText('Colaboradora del norte')).toBeVisible();
  await expect(page.getByLabel('Filtrar por sucursal')).toHaveCount(0);
  await page.getByLabel('Perfil activo').selectOption('1');
  await page.getByLabel('Filtrar por sucursal').selectOption('2');
  await expect(page.getByText('Colaborador del sur')).toBeVisible();
  await expect(page.getByText('Colaboradora del norte')).toHaveCount(0);
});

test('un intento en conflicto actualiza el último resultado sin repetir el envío', async ({ page }) => {
  let attemptsRemaining = 1;
  await page.route('**/api/academy/v1/**', route => {
    const path = new URL(route.request().url()).pathname;
    const summary = { ...course, completedLessons: 2, progressPercent: 100 };
    if (path.endsWith('/courses')) return route.fulfill({ json: [summary] });
    if (path.endsWith('/courses/1')) return route.fulfill({ json: {
      ...summary, passingScore: 80, attemptsRemaining, lastScore: attemptsRemaining ? 33.33 : 66.67, certificate: null,
      lessons: [{ id: 1, order: 1, title: 'Recepción', content: '', completed: true, locked: false }],
    } });
    if (path.endsWith('/exam')) return route.fulfill({ json: exam });
    expect(path).toContain('/attempts');
    expect(attemptsRemaining).toBe(1);
    attemptsRemaining = 0;
    return route.fulfill({ status: 409, json: { message: 'El último intento ya fue registrado.' } });
  });
  await openAcademy(page, 4);
  await page.getByRole('button', { name: /Cuidado de prendas/ }).click();
  await page.getByRole('button', { name: 'Presentar examen' }).click();
  await page.getByRole('radio', { name: 'La etiqueta' }).check();
  await page.getByRole('button', { name: 'Entregar examen' }).click();
  await expect(page.getByRole('alert')).toContainText('409');
  await expect(page.getByText('66.67%')).toBeVisible();
  await expect(page.getByRole('button', { name: 'Presentar examen' })).toBeDisabled();
});

test('la API puede rechazar un avance y el portal conserva la lección pendiente', async ({ page }) => {
  const summary = { ...course, completedLessons: 0, progressPercent: 0 };
  await page.route('**/api/academy/v1/courses', route => route.fulfill({ json: [summary] }));
  await page.route('**/api/academy/v1/courses/1', route => route.fulfill({ json: {
    ...summary, passingScore: 80, attemptsRemaining: 3, lastScore: null, certificate: null,
    lessons: [{ id: 1, order: 1, title: 'Recepción', content: 'Inspeccionar', completed: false, locked: false }],
  } }));
  await page.route('**/lessons/1/complete', route => route.fulfill({
    status: 422, json: { message: 'Falta un requisito de la lección.' },
  }));
  await openAcademy(page, 4);
  await page.getByRole('button', { name: /Cuidado de prendas/ }).click();
  await page.getByRole('button', { name: 'Completar lección' }).click();
  await expect(page.getByRole('alert')).toContainText('422');
  await expect(page.getByRole('button', { name: 'Completar lección' })).toBeEnabled();
  await expect(page.getByRole('button', { name: 'Presentar examen' })).toBeDisabled();
});
