import { expect, test, type Page } from '@playwright/test';

const branches = [{ id: 1, code: 'NTE', name: 'Norte' }, { id: 2, code: 'SUR', name: 'Sur' }];
const users = [
  { id: 1, fullName: 'Ana', role: 'AdminCorporativo', branchId: 1, branchName: 'Norte' },
  { id: 4, fullName: 'Sofía', role: 'Colaborador', branchId: 1, branchName: 'Norte' },
  { id: 5, fullName: 'Miguel', role: 'Colaborador', branchId: 2, branchName: 'Sur' },
];
const survey = { id: 1, title: 'Encuesta de clima', quizType: 'Survey', questionCount: 1 };
const question = { id: 1, quizId: 1, sortOrder: 1, prompt: '¿Cómo estás?', options: [
  { id: 1, questionId: 1, optionText: 'Bien' },
] };

async function openSurvey(page: Page) {
  await page.route('**/api/directory/users', route => route.fulfill({ json: users }));
  await page.route('**/api/directory/branches', route => route.fulfill({ json: branches }));
  await page.route('**/api/quizzes', route => route.fulfill({ json: [survey] }));
  await page.route('**/api/quizzes/1', route => route.fulfill({ json: { ...survey, questions: [question] } }));
  await page.goto('/');
  await page.locator('header select').selectOption('4');
  await page.getByRole('button', { name: /Encuesta de clima/ }).click();
}

test('cada perfil responde con un formulario independiente', async ({ page }) => {
  await page.route('**/results', route => route.fulfill({ json: [] }));
  await openSurvey(page);
  await page.getByRole('radio', { name: 'Bien' }).check();
  await page.locator('header select').selectOption('5');
  await expect(page.getByRole('radio', { name: 'Bien' })).not.toBeChecked();
});

test('un error al cambiar de perfil descarta el historial anterior', async ({ page }) => {
  await page.route('**/results', route => {
    if (route.request().headers()['x-user-id'] === '5') {
      return route.fulfill({ status: 403, json: { message: 'Consulta denegada' } });
    }
    return route.fulfill({ json: [{ submissionId: 1, userName: 'Resultado de Sofía', branchName: 'Norte',
      submittedAt: '2026-11-15T15:30:00Z', correctAnswers: 1, totalQuestions: 1, score: 100 }] });
  });
  await openSurvey(page);
  await expect(page.getByText('Resultado de Sofía')).toBeVisible();
  await page.locator('header select').selectOption('5');
  await expect(page.getByRole('alert')).toContainText('Consulta denegada');
  await expect(page.getByText('Resultado de Sofía')).toHaveCount(0);
});

test('envía una encuesta con el perfil activo y permite filtrar al administrador', async ({ page }) => {
  await page.route('**/results*', route => route.fulfill({ json: [] }));
  await page.route('**/submit', route => {
    const request = route.request();
    expect(request.headers()['x-user-id']).toBe('4');
    expect(request.headers()['x-intranet-module']).toBeUndefined();
    expect(request.postDataJSON()).toEqual({ answers: [{ questionId: 1, selectedOptionId: 1 }] });
    return route.fulfill({ json: { id: 1, message: 'Encuesta guardada.' } });
  });
  await openSurvey(page);
  await page.getByRole('radio', { name: 'Bien' }).check();
  await page.getByRole('button', { name: 'Enviar respuestas' }).click();
  await expect(page.getByText('Encuesta guardada.')).toBeVisible();
  await expect(page.getByLabel('Sucursal')).toHaveCount(0);
  await page.getByLabel('Perfil activo').selectOption('1');
  const filtered = page.waitForRequest('**/results?branchId=2');
  await page.getByLabel('Sucursal').selectOption('2');
  expect((await filtered).headers()['x-user-id']).toBe('1');
  await expect(page.getByText('Sin respuestas registradas para este perfil o filtro.')).toBeVisible();
});
