# Corporate Academy

El portal conserva las encuestas de QuizBuilder y añade cursos con lecciones secuenciales, un examen final y certificados. El curso de muestra, **Manejo de prendas delicadas**, utiliza el examen que ya venía en el proyecto. El detalle de los defectos encontrados y las comprobaciones está en [la auditoría](AUDIT_LOG.md).

## Arranque en Windows

Desde un clon del repositorio, abre dos terminales de PowerShell. Necesitas el **SDK de .NET 10** y **Node.js 24 con npm**. Se verificó con SDK 10.0.405 y Node 24.16.0.

**Terminal 1 · API y base de datos**

```powershell
cd backend/QuizBuilder.Api
dotnet restore --source https://api.nuget.org/v3/index.json
dotnet run --launch-profile http --no-restore
```

La API escucha en [localhost:5000](http://localhost:5000/api/quizzes) y expone [Swagger](http://localhost:5000/swagger). El primer arranque crea `intranet_dev.db` en la carpeta del proyecto, ejecuta las migraciones de EF Core y carga los datos de muestra. Los siguientes arranques conservan el progreso. La solución utiliza SQLite. El archivo `database/schema.sql` describe el punto de partida en SQL Server.

**Terminal 2 · Portal**

```powershell
cd frontend
npm ci
npm run dev
```

Abre [localhost:3000](http://localhost:3000). Rspack reenvía las peticiones `/api` a la API en el puerto 5000. Para usar otra base, establece `$env:ConnectionStrings__DefaultConnection = 'Data Source=D:\ruta\academia.db'` en la terminal de la API antes de arrancar.

## Recorrido de evaluación

1. En **QuizBuilder**, abre la encuesta, envía una respuesta y comprueba el recibo y el historial del perfil.
2. Con **Sofía Ramírez** (colaboradora de Norte), abre **Corporate Academy → Manejo de prendas delicadas**. Completa las tres lecciones en orden. El catálogo y el detalle muestran el progreso guardado.
3. Presenta el examen. Una nota de **80 %** o superior en este curso emite una constancia con folio. Al volver al curso o recargar la página se recuperan la última nota, los intentos y el certificado.
4. Cambia a **Carlos Ortega** para ver el cumplimiento de Norte. Con **Diana Salazar** verás Sur. Con **Laura Méndez** puedes consultar todas las sucursales y filtrar los resultados. El informe incluye también a quienes aún no han empezado.

## Modelo y reglas

- **Cuestionario y entrega.** `Courses.QuizId` enlaza el curso con un examen activo. Preguntas y opciones se leen de QuizBuilder. El mismo motor proyecta un DTO público sin la clave y comprueba que cada opción pertenece a la pregunta enviada. El examen exige todas las respuestas. Una entrega guarda sus respuestas, aciertos y total de preguntas en una misma operación. Los resultados posteriores usan esos conteos.
- **Lección y avance.** El orden de una lección es único dentro de su curso. El avance tiene clave por usuario y lección, con hora UTC. Repetir un avance ya confirmado devuelve éxito. Para avanzar, el servidor comprueba todas las lecciones anteriores. Para presentar el examen exige al menos una lección y el curso completamente recorrido.
- **Intento y certificado.** Un intento pertenece a un colaborador y un curso, apunta a una entrega de QuizBuilder y lleva un número de 1 a 3. Los envíos históricos de QuizBuilder siguen en su historial y quedan fuera de este cupo. Aprobar cierra el examen aunque queden intentos sin consumir. El certificado identifica el intento aprobatorio y conserva el folio y la fecha UTC.
- **Datos existentes.** Al encontrar las siete tablas del proyecto inicial sin historial de migraciones, la API adopta ese esquema y aplica las actualizaciones en el mismo archivo. Para los envíos anteriores, fija la nota que se podía calcular con las preguntas y claves disponibles al migrar. Una clave modificada antes de ese momento solo puede reconstruirse con un respaldo anterior. La corrección de acentos compara cada valor original antes de actualizarlo. Una base que solo contiene encuestas puede seguir utilizándolas sin el examen de muestra.

### Concurrencia

`AcademyWrites` inicia una transacción serializable en SQLite **antes** de comprobar el avance, los intentos consumidos y la existencia del certificado. El proveedor obtiene la reserva de escritura al iniciar la transacción. Otra conexión debe esperar o recibe un conflicto de escritura. La entrega, el intento y el certificado se confirman juntos.

La clave primaria `(CourseId, UserId, Number)` y una restricción entre 1 y 3 limitan los intentos también en la base. La clave `(CourseId, UserId)` permite un certificado y su folio tiene un índice único. Con dos intentos ya consumidos, la petición que obtiene la tercera plaza puede aprobar. Las demás reciben `409`. El cliente recupera el estado vigente y evita volver a enviar automáticamente.

### Identidad y cumplimiento

En el perfil local `Development`, el selector utiliza `X-User-Id` para cambiar entre los usuarios de muestra. El servidor carga el rol y la sucursal desde la base. Fuera de desarrollo, las operaciones con identidad requieren un principal autenticado cuyo `NameIdentifier` corresponda al usuario de intranet. La conexión a un proveedor corporativo de identidad queda a cargo del despliegue.

Los cursos disponibles se consideran asignados a todos los colaboradores. El informe calcula el porcentaje de cursos aprobados sobre las parejas **colaborador–curso** del ámbito visible. El promedio usa la nota del último intento de cada pareja evaluada. Si nadie ha rendido un examen, se muestra el promedio vacío. Los estados son **Pendiente**, **En progreso** tras el primer avance, **Aprobado** al emitir el certificado y **Reprobado** al agotar los tres intentos. Un gerente que solicite otra sucursal recibe `403`.

## Contrato de Academy

Todas las rutas de la tabla empiezan por `/api/academy/v1` y requieren `X-Intranet-Module: academy`. Un valor distinto o ausente devuelve `400`. Las encuestas mantienen su prefijo y su contrato principal.

| Método y ruta relativa | Resultado |
| --- | --- |
| `GET /courses` | Catálogo y progreso del colaborador |
| `GET /courses/{id}` | Lecciones, bloqueos, última nota, intentos restantes y certificado |
| `PUT /courses/{id}/lessons/{lessonId}/complete` | Marca la lección y devuelve `204`. Un salto de orden devuelve `422` |
| `GET /courses/{id}/exam` | Examen disponible para el colaborador |
| `POST /courses/{id}/attempts` | Recibe un objeto con la lista `answers`. Cada elemento contiene `questionId` y `selectedOptionId`. Devuelve la nota, los intentos restantes y el certificado cuando corresponde |
| `GET /compliance?branchId={id}` | Indicadores y filas por colaborador y curso. El filtro es opcional |

## Verificación

Desde la raíz, con Python 3.11 o superior, ejecuta las pruebas HTTP. Cada caso utiliza una base temporal. La prueba de concurrencia distribuye cuatro peticiones entre dos procesos de la API conectados al mismo archivo SQLite.

```powershell
dotnet build backend/QuizBuilder.Api/QuizBuilder.Api.csproj
python -m unittest discover -s tests -v
```

Para verificar el cliente en Windows, instala Microsoft Edge y ejecuta lo siguiente en `frontend` después de `npm ci`.

```powershell
npm run typecheck
npm run build
node --test tests/api.contrato.mjs
npm run test:ui
```

Las pruebas de navegador arrancan su propio Rspack en el puerto 3017 y controlan las respuestas HTTP para comprobar casos como un conflicto entre envíos, una carga fallida o un cambio de perfil. El recorrido con la API real también se verificó en Edge desde la primera lección hasta la persistencia del folio y el filtro por sucursal.

## Escalabilidad

- **Exámenes.** Cuando cuatro solicitudes compitieron por el tercer intento de un colaborador, se registró un intento, se emitió un certificado y las otras tres recibieron `409`. La capacidad bajo carga sostenida sigue sin medirse. SQLite admite una escritura a la vez por archivo. Si muchos colaboradores entregan al mismo tiempo, convendría medir la latencia y los bloqueos antes de decidir si migrar a SQL Server.
- **Cumplimiento.** El panel carga una fila por colaborador y curso y calcula los indicadores en memoria. Con 5.000 colaboradores y 20 cursos, la vista corporativa devolvería 100.000 filas en una petición. Para ese volumen, convendría calcular los indicadores en SQL y paginar la tabla.
