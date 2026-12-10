import assert from 'node:assert/strict';
import { test } from 'node:test';
import { checkedResponse, HttpError } from '../src/services/api.ts';

test('las respuestas exitosas conservan los datos recibidos', async (t) => {
  t.mock.method(globalThis, 'fetch', async () => Response.json({ titulo: 'Recepción' }));
  const response = await checkedResponse('/api/cursos');
  assert.deepEqual(await response.json(), { titulo: 'Recepción' });
});

test('el cliente conserva el estado HTTP y prioriza el mensaje del servidor', async (t) => {
  t.mock.method(globalThis, 'fetch', async () => Response.json({ message: 'Intento ya registrado' }, { status: 409 }));
  await assert.rejects(checkedResponse('/api/cursos'), {
    name: 'Error', status: 409, message: '409 · Intento ya registrado',
  });
});

for (const [status, body, expected] of [
  [403, 'sin formato JSON', 'Tu perfil no tiene acceso a esta operación.'],
  [409, '{}', 'Los datos cambiaron. Consulta el estado actual antes de volver a intentarlo.'],
  [422, '{"message":4}', 'Todavía no se cumplen los requisitos de esta operación.'],
  [401, '{"message":"  "}', 'Selecciona un perfil válido para continuar.'],
  [503, '"Servicio detenido"', 'No se pudo completar la solicitud.'],
]) {
  test(`el cliente explica el error ${status} cuando falta un mensaje de texto`, async (t) => {
    t.mock.method(globalThis, 'fetch', async () => new Response(body, { status }));
    await assert.rejects(checkedResponse('/api/cursos'), error =>
      error instanceof HttpError && error.status === status && error.message === `${status} · ${expected}`);
  });
}
