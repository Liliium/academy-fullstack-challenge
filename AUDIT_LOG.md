# Auditoría de QuizBuilder

Se revisó el proyecto inicial `75e1414`. La referencia funcional fue una encuesta que un colaborador puede abrir, responder y consultar desde `/api/quizzes`. Los dos envíos históricos del examen de prendas permitieron contrastar las notas antes y después de editar una pregunta.

## Backend y base de datos

| Hallazgo y causa raíz | Riesgo en producción | Corrección y comprobación |
| --- | --- | --- |
| **Clave expuesta.** `Controllers/QuizzesController.cs` devolvía el grafo de entidades del detalle, incluido `Options.IsCorrect`. | El participante recibía la clave de calificación junto con las preguntas. | `Quizzes/QuizEngine.cs` proyecta campos explícitos para encuestas y exámenes. La prueba HTTP recorre todas las opciones de un examen y comprueba la ausencia de la clave. |
| **Identidad y permisos.** El controlador aceptaba un entero de la cabecera como identidad. La edición de preguntas y la consulta de resultados carecían de autorización. `DirectoryController.cs` publicaba el directorio completo. | Una edición podía modificar la evaluación de toda la empresa. Los nombres, las sucursales y las notas quedaban disponibles fuera del ámbito del empleado. | `Security/IntranetUser.cs` resuelve un usuario existente. El selector mediante cabecera se limita a desarrollo. La edición requiere administrador. El historial limita al colaborador a sus envíos y al gerente a su sucursal. En producción, el directorio requiere identidad autenticada y limita su alcance. Las pruebas HTTP verifican respuestas 401 y 403 y los resultados de cinco perfiles de dos sucursales. |
| **Envíos inconsistentes.** `Submit` guardaba identificadores recibidos sin comprobar si una pregunta pertenecía al cuestionario, si la opción pertenecía a la pregunta o si se repetía una pregunta. | Un registro incoherente podía inflar una calificación o volver imposible interpretar las respuestas. | `QuizEngine` valida las relaciones antes de guardar y calcula aciertos en el servidor. El envío legado se reserva a encuestas activas. Las pruebas verifican que duplicados y opciones ajenas reciben 422 y dejan intacto el historial, y que una encuesta válida sigue produciendo un recibo. |
| **Notas variables.** `GetResults` volvía a contar las preguntas y consultaba la clave vigente cada vez que se abría el historial. | Cambiar una pregunta modificaba retrospectivamente una nota emitida. | `QuizSubmission` conserva aciertos y total en el momento de la entrega. La migración calcula ambos para envíos previos con los datos disponibles al actualizar. En el código original, una edición administrativa cambió **100 % y 33,33 %** a **66,67 % y 66,67 %**. La misma prueba, tras la corrección, conserva las dos notas originales. |
| **Consultas por fila y respuesta.** `GetResults` cargaba todos los envíos, filtraba la sucursal en memoria y buscaba usuarios, sucursales, respuestas y opciones dentro de bucles. | El tiempo de respuesta y los viajes a la base crecían con el volumen del historial. | `LegacyQuizService.ResultsAsync` aplica el alcance en SQL y proyecta los datos de una vez. En SQLite se midieron **dos comandos SQL por petición** tanto con cero como con quince envíos. Un comando resolvió la identidad y el otro leyó el historial. |
| **Actualización de instalaciones existentes.** `Program.cs` usaba `EnsureCreated`, que solo inicializa una base nueva. | Una instalación que ya tuviera encuestas podía arrancar con un esquema incompatible y perder el acceso a sus registros. | Al arrancar, `Data/DatabaseUpgrade.cs` reconoce el esquema heredado y aplica migraciones de EF. La prueba de actualización usa el DDL extraído de una base creada por el proyecto original. Conserva una pregunta personalizada y un envío ajeno a la semilla, incluso tras editar la clave y reiniciar la API. |
| **Dependencias con avisos publicados.** El grafo inicial de `QuizBuilder.Api.csproj` incluía el binario nativo de SQLite 2.1.11 de SQLitePCLRaw y `System.Security.Cryptography.Pkcs` 9.0.4. | Se distribuían dependencias con avisos de corrupción de memoria y denegación de servicio. | Se actualizó EF Core a 10.0.16 y se retiró el proveedor SQL Server que la API local nunca utilizaba. La restauración y la auditoría de dependencias transitivas de NuGet finalizaron sin avisos conocidos. [Aviso de SQLitePCLRaw](https://github.com/advisories/GHSA-2m69-gcr7-jv3q) · [Aviso de .NET](https://github.com/advisories/GHSA-846f-f764-76mx) |
| **Texto dañado en la semilla.** `Data/AppDbContext.cs` contenía nombres, preguntas y opciones con bytes UTF-8 interpretados como caracteres de otra codificación. | El portal mostraba nombres y preguntas ilegibles. Sobrescribir la semilla de forma indiscriminada también habría eliminado cambios de la sucursal. | La migración `RestaurarTextos` corrige cada campo solo cuando coinciden el identificador y el texto original. La prueba de actualización conserva una pregunta editada localmente. En la comprobación de extremo a extremo el panel gerencial mostró el nombre «Sofía» con la acentuación correcta. |
| **Zona horaria del historial.** La lectura de `SubmittedAt` desde SQLite en `QuizzesController.GetResults` perdía la marca UTC del recibo. | El navegador podía interpretar una fecha UTC como hora local y desplazar la entrega varias horas. | La proyección de `LegacyQuizService` devuelve el instante almacenado con zona UTC. La prueba de una encuesta comprueba la zona y compara la fecha de su recibo con la del historial. |

Las dos cifras de un envío anterior solo se pueden recuperar a partir de la información existente al migrar. Si la clave ya había cambiado y la organización conserva una nota oficial diferente, esa nota requiere conciliación con su fuente histórica.

## Cliente

| Hallazgo y causa raíz | Riesgo en producción | Corrección y comprobación |
| --- | --- | --- |
| **Dependencias del servidor de desarrollo.** La versión inicial de Rspack incorporaba seis avisos en su cadena de herramientas, incluidos uno crítico en `websocket-driver` y uno alto en `sockjs`. | Los equipos que ejecutan el servidor de desarrollo quedan expuestos a fallas de sus dependencias. | Se actualizaron Rspack y su servidor, se adaptó el proxy de `/api` y se mantuvo Tailwind. Tras una instalación limpia con `npm ci`, `npm audit` informó cero avisos. Se recompilaron el cliente y sus estilos. |
| **Respuestas de otro perfil.** `src/App.tsx` conservaba la instancia de `QuizRenderer` al cambiar el usuario o el cuestionario. | El nuevo participante podía enviar una selección iniciada por otra persona. | El formulario se reinicia para la combinación de usuario y cuestionario. Una prueba de Playwright en Edge marca una respuesta, cambia de perfil y comprueba que el nuevo formulario se abre sin selección. |
| **Historial obsoleto tras un error.** `src/components/ResultsPanel.tsx` conservaba las filas anteriores y solo escribía el fallo en la consola. Una respuesta tardía también podía actualizar una vista que ya había cambiado de perfil. | El panel podía mostrar los resultados de la consulta anterior, incluso después de un rechazo de acceso. | La consulta descarta datos previos al cambiar de contexto, ignora respuestas caducadas y representa el error HTTP. La prueba de navegador cambia de perfil, recibe 403, comprueba el mensaje y verifica que la fila del perfil anterior desaparece. |

## Repetir la verificación

Los siguientes comandos se ejecutan desde la raíz con .NET 10 y Python 3.11 o superior.

```powershell
dotnet build backend/QuizBuilder.Api/QuizBuilder.Api.csproj
python -m unittest discover -s tests -p test_quizbuilder.py -v
python -m unittest discover -s tests -p test_migracion.py -v
dotnet package list --project backend/QuizBuilder.Api/QuizBuilder.Api.csproj --vulnerable --include-transitive
```

Las pruebas HTTP arrancan la API en un puerto local y utilizan bases SQLite temporales. Los casos de navegador del módulo legado se encuentran en `frontend/tests/portal.spec.ts`.
