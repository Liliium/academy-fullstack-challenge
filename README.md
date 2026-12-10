# Reto TÃ©cnico Full-Stack: Continuidad y ExtensiÃ³n â€” Corporate Academy

## Contexto
En nuestra intranet corporativa ya existe un mÃ³dulo llamado **QuizBuilder** (`/api/quizzes/*`), utilizado actualmente por operaciones para encuestas internas y checklists.

El objetivo del negocio es lanzar **Corporate Academy (eLearning)** reutilizando este constructor de cuestionarios como motor de exÃ¡menes, **sin romper las encuestas existentes ni duplicar tablas de preguntas/opciones**.

* **Tiempo estimado:** 4 a 6 horas.
* **Stack obligatorio:**
  * **Backend:** C# / .NET 10 (o superior), ASP.NET Core Web API, Entity Framework Core.
  * **Base de Datos:** SQL Server (script base incluido en `/database/schema.sql`) o SQLite para desarrollo local.
  * **Frontend:** React + TypeScript + **Rspack** + **Tailwind CSS** *(prohibido migrar a Vite, Create React App o frameworks CSS alternativos)*.

---

## Estructura del Repositorio Base

```text
â”œâ”€â”€ database/
â”‚   â””â”€â”€ schema.sql            # DDL y datos semilla (SQL Server) del mÃ³dulo legado QuizBuilder
â”œâ”€â”€ backend/
â”‚   â””â”€â”€ QuizBuilder.Api/      # API .NET 10 funcional (SQLite preconfigurado con seed automÃ¡tico)
â””â”€â”€ frontend/                 # SPA React + TypeScript + Rspack + Tailwind CSS
```

### CÃ³mo levantar el proyecto base en Windows (PowerShell)

**Backend:**
```powershell
cd backend/QuizBuilder.Api
dotnet restore
dotnet run
# Disponible en http://localhost:5000 (Swagger en http://localhost:5000/swagger)
```

**Frontend:**
```powershell
cd frontend
npm install
npm run dev
# Disponible en http://localhost:3000
```

> **Nota sobre base de datos:** El proyecto arranca con SQLite (`intranet_dev.db`) mediante `EnsureCreated()` para que puedas probar el mÃ³dulo actual de inmediato. Si agregas Migraciones de EF Core o cambias a SQL Server usando `database/schema.sql`, documenta los pasos exactos en tu `README_SOLUCION.md`.

---

## Fase 1: AuditorÃ­a y Saneamiento del MÃ³dulo Existente (Continuidad)

Antes de construir nuevas funcionalidades, audita el cÃ³digo actual en `/backend` y `/frontend`:

1. **Detecta y corrige** los defectos de **seguridad, rendimiento (EF Core / SQL) e integridad histÃ³rica de datos** presentes en el mÃ³dulo `QuizBuilder`.
2. **Regla de no regresiÃ³n:** Las encuestas existentes (`Type = "Survey"`) y sus endpoints bajo `/api/quizzes/*` deben seguir funcionando sin romper su contrato principal.
3. Documenta en un archivo `AUDIT_LOG.md` en la raÃ­z del repositorio:
   * Cada defecto encontrado (archivo y causa raÃ­z).
   * QuÃ© riesgo representarÃ­a en producciÃ³n.
   * CÃ³mo lo resolviste y cÃ³mo verificaste la correcciÃ³n.

---

## Fase 2: ExtensiÃ³n para Corporate Academy (ReutilizaciÃ³n y Arquitectura)

Construye el nuevo mÃ³dulo de capacitaciÃ³n bajo las siguientes reglas estrictas:

### 1. Convenciones y Aislamiento de API
* Todos los endpoints nuevos deben usar el prefijo exacto `/api/academy/v1/`.
* Implementa un **Middleware** que exija el header `X-Intranet-Module: academy` **Ãºnicamente** en las rutas `/api/academy/v1/*` (si falta o tiene otro valor, responder `400 Bad Request`). Las rutas legadas `/api/quizzes/*` **no deben exigir** este header.
* Separa responsabilidades usando InyecciÃ³n de Dependencias (Controladores delgados, Servicios de dominio, DTOs separados de las Entidades).

### 2. Modelado de Datos (`schema.sql` actualizado o Migraciones EF Core)
Extiende el modelo para soportar:
* **Cursos** (`Courses`) compuestos por **Lecciones ordenadas** (`Lessons` con campo `Order`: 1, 2, 3...).
* **Progreso del colaborador** (`LessonProgress` con fecha/hora en UTC).
* **VinculaciÃ³n con QuizBuilder:** Relaciona un Curso con un Cuestionario existente para que opere como examen final (con calificaciÃ³n mÃ­nima aprobatoria, ej. `80.00`, y un lÃ­mite mÃ¡ximo de **3 intentos**).
* **Certificados** (`Certificates`) emitidos automÃ¡ticamente al aprobar (con folio Ãºnico y fecha de emisiÃ³n).
* *DecisiÃ³n arquitectÃ³nica:* Extiende el esquema sin contaminar innecesariamente las tablas base del `QuizBuilder` y asegurando que editar una pregunta o respuesta correcta en el futuro **nunca altere calificaciones histÃ³ricas ya emitidas**.

### 3. Reglas CrÃ­ticas de Negocio (100% validadas en Backend)
1. **Zero-Trust en Evaluaciones:** El endpoint que entrega las preguntas de un examen jamÃ¡s debe exponer cuÃ¡l es la opciÃ³n correcta (`isCorrect`). La calificaciÃ³n se calcula exclusivamente en el servidor.
2. **ProgresiÃ³n Secuencial Estricta:** Un colaborador no puede marcar como completada la LecciÃ³n $N$ sin haber completado la LecciÃ³n $N-1$, ni puede enviar el examen final si no tiene el 100% de las lecciones terminadas. Si alguien invoca la API directamente saltÃ¡ndose el orden, el backend debe rechazarlo (`403 Forbidden` o `422 Unprocessable Entity`).
3. **LÃ­mite de Intentos y Concurrencia:** Cada curso permite **mÃ¡ximo 3 intentos**. Si un usuario dispara dos o mÃ¡s peticiones simultÃ¡neas al enviar su intento #3 (doble clic o *race condition*), el sistema debe garantizar que **no se registren mÃ¡s de 3 intentos ni se emitan certificados duplicados**, respondiendo `409 Conflict` a las peticiones en conflicto.
4. **Aislamiento por Sucursal:** El endpoint gerencial de cumplimiento (`GET /api/academy/v1/compliance`) debe restringir los resultados en backend segÃºn el rol del usuario activo (`GerenteSucursal` solo puede ver colaboradores de su propia sucursal; `AdminCorporativo` puede consultar todas o filtrar por sucursal).

---

## Fase 3: Frontend (React + TypeScript + Rspack + Tailwind CSS)

Manteniendo la configuraciÃ³n de **Rspack** y los estilos al 100% en **Tailwind CSS**:

1. **Vista Colaborador (PestaÃ±a Corporate Academy):**
   * CatÃ¡logo de cursos con barra de progreso real (%).
   * Vista de detalle del curso con lecciones bloqueadas visualmente hasta completar la anterior y botÃ³n para marcar avance.
   * Pantalla de Examen Final **reutilizando el componente `QuizRenderer`** existente (adaptado para modo `survey` vs `exam`), mostrando intentos restantes, resultado obtenido y una tarjeta/constancia visual con el **folio Ãºnico del certificado** cuando apruebe.
2. **Vista Cumplimiento (Gerente de Sucursal / Admin Corporativo):**
   * Panel con indicadores clave (total de colaboradores, % de cursos completados, promedio de calificaciÃ³n) y tabla de estatus por colaborador (Pendiente, En progreso, Aprobado, Reprobado).
   * Manejo limpio de estados de carga (`loading`), errores HTTP (incluyendo `403`, `409`, `422`) y tipado estricto en TypeScript (evitar `any`).

---

## Entregables y Control de Versiones

1. Repositorio en GitHub con tu soluciÃ³n ejecutable en Windows.
2. Archivo `AUDIT_LOG.md` (hallazgos y correcciones de la Fase 1).
3. Archivo `README_SOLUCION.md` con:
   * Instrucciones exactas para levantar BD, backend y frontend.
   * ExplicaciÃ³n de tus decisiones de modelado para reutilizar `QuizBuilder`.
   * Estrategia tÃ©cnica usada para resolver la concurrencia en intentos y certificados.
4. **Historial de Git obligatorio (Commits SemÃ¡nticos):** Debes trabajar con commits progresivos que separen claramente las correcciones al cÃ³digo legado (`fix: ...`) del desarrollo nuevo (`feat: ...`). **Un repositorio subido en 1 o 2 commits masivos anularÃ¡ la prueba.**

