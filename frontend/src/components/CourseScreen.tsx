import { useCallback, useState } from 'react';
import { completeLesson, courseDetail, courseExam, submitAttempt } from '../services/academy';
import { errorMessage, HttpError } from '../services/api';
import type { CourseDetail, Lesson } from '../types/academy';
import type { QuizAnswer } from '../types/quiz';
import { Progress } from './Progress';
import { QuizRenderer } from './QuizRenderer';
import { RemoteContent } from './RemoteContent';
import { Feedback, type Notice } from './Feedback';

function requiresRefresh(error: unknown) {
  return error instanceof HttpError && [409, 422].includes(error.status);
}

function useCourseActions(userId: number, courseId: number) {
  const [revision, setRevision] = useState(0);
  const [notice, setNotice] = useState<Notice>();
  const refresh = () => setRevision(n => n + 1);

  function showError(error: unknown) {
    setNotice({ text: errorMessage(error), ok: false });
    if (requiresRefresh(error)) refresh();
  }

  async function finishLesson(lesson: Lesson) {
    setNotice(undefined);
    try {
      await completeLesson(userId, courseId, lesson.id);
      setNotice({ text: `Completaste «${lesson.title}».`, ok: true });
      refresh();
    } catch (error) {
      showError(error);
    }
  }

  async function finishExam(answers: QuizAnswer[]) {
    setNotice(undefined);
    try {
      const result = await submitAttempt(userId, courseId, answers);
      const message = `${result.passed ? 'Examen aprobado' : 'Examen reprobado'} · ${result.score}%.`;
      setNotice({ text: message, ok: true });
      refresh();
      return message;
    } catch (error) {
      if (requiresRefresh(error)) showError(error);
      throw error;
    }
  }

  return { notice, revision, finishLesson, finishExam };
}

export function CourseScreen({ courseId, userId, onBack }: { courseId: number; userId: number; onBack: () => void }) {
  const { notice, revision, finishLesson, finishExam } = useCourseActions(userId, courseId);
  const load = useCallback(() => courseDetail(userId, courseId), [userId, courseId]);
  return <section className="space-y-5">
    <button type="button" onClick={onBack} className="rounded text-sm font-semibold text-sky-800 hover:underline">← Mis cursos</button>
    <Feedback notice={notice} />
    <RemoteContent key={revision} load={load} loading="Cargando el curso…">{course => <>
      <div className="grid gap-6 rounded-xl border border-slate-200 bg-white p-6 shadow-sm md:grid-cols-[2fr_1fr] md:items-center">
        <div><h2 className="text-3xl font-bold tracking-tight">{course.title}</h2>
          {course.description && <p className="mt-2 text-slate-600">{course.description}</p>}</div>
        <Progress percent={course.progressPercent} completed={course.completedLessons} total={course.lessonCount} />
      </div>
      <div className="grid items-start gap-5 lg:grid-cols-[3fr_2fr]">
        <LessonList lessons={course.lessons} onComplete={finishLesson} />
        <FinalExam course={course} userId={userId} onSubmit={finishExam} />
      </div>
    </>}</RemoteContent>
  </section>;
}

function LessonList({ lessons, onComplete }: { lessons: Lesson[]; onComplete: (lesson: Lesson) => Promise<void> }) {
  const [savingId, setSavingId] = useState<number>();
  async function complete(lesson: Lesson) {
    setSavingId(lesson.id);
    try { await onComplete(lesson); } finally { setSavingId(undefined); }
  }
  return <section className="space-y-3">
    <h3 className="text-xl font-bold">Lecciones</h3>
    {lessons.length === 0 && <p className="text-slate-600">Este curso aún no tiene lecciones.</p>}
    <ol className="space-y-3">{lessons.map(lesson =>
      <li key={lesson.id} className={lesson.locked ?
        'rounded-xl border border-slate-200 bg-slate-100 p-4 text-slate-600' : 'rounded-xl border border-slate-200 bg-white p-4 shadow-sm'}>
        {lesson.locked ? <p><span className="font-semibold">{lesson.order}. {lesson.title}</span>
          <span className="ml-2 text-sm">Bloqueada</span></p> :
          <details open={!lesson.completed}>
            <summary className="cursor-pointer font-semibold">{lesson.order}. {lesson.title}
              {lesson.completed && <span className="ml-2 text-sm font-medium text-emerald-800">Completada</span>}</summary>
            <p className="mb-3 mt-3 whitespace-pre-line text-sm leading-6 text-slate-700">{lesson.content}</p>
            {!lesson.completed && <button type="button" onClick={() => complete(lesson)} disabled={savingId !== undefined}
              className="rounded-lg bg-sky-700 px-4 py-2 text-sm font-semibold text-white hover:bg-sky-800 disabled:opacity-50">
              {savingId === lesson.id ? 'Guardando…' : 'Completar lección'}</button>}
          </details>}
      </li>)}</ol>
  </section>;
}

function FinalExam({ course, userId, onSubmit }: {
  course: CourseDetail; userId: number; onSubmit: (answers: QuizAnswer[]) => Promise<string>;
}) {
  const [open, setOpen] = useState(false);
  const load = useCallback(() => courseExam(userId, course.id), [course.id, userId]);
  const certificate = course.certificate;
  return <div className="space-y-4">
    <section className="space-y-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <h3 className="text-xl font-bold">Examen final</h3>
      <dl className="divide-y divide-slate-100 text-sm">
        <div className="flex justify-between gap-3 py-2"><dt>Calificación mínima</dt><dd className="font-bold">{course.passingScore}%</dd></div>
        <div className="flex justify-between gap-3 py-2"><dt>Intentos restantes</dt><dd className="font-bold">{course.attemptsRemaining}</dd></div>
        {course.lastScore !== null && <div className="flex justify-between gap-3 py-2"><dt>Última calificación</dt>
          <dd className="font-bold">{course.lastScore}%</dd></div>}
      </dl>
      {!certificate && !open && <ExamAccess course={course} onOpen={() => setOpen(true)} />}
    </section>
    {open && <RemoteContent load={load} loading="Cargando examen…">{quiz =>
      <QuizRenderer quiz={quiz} mode="exam" onSubmit={onSubmit} />}</RemoteContent>}
    {certificate && <section className="rounded-xl border border-emerald-300 border-l-4 bg-emerald-50 p-5 text-emerald-950">
      <h3 className="text-xl font-bold">Constancia de aprobación</h3>
      <p className="mt-2 text-sm">{course.title}</p>
      <dl className="mt-4 space-y-2 text-sm">
        <div><dt className="font-semibold">Folio del certificado</dt><dd className="break-all font-mono">{certificate.folio}</dd></div>
        <div><dt className="font-semibold">Fecha de emisión</dt><dd><time dateTime={certificate.issuedAt}>
          {new Date(certificate.issuedAt).toLocaleDateString('es-MX', { dateStyle: 'long' })}</time></dd></div>
      </dl>
    </section>}
  </div>;
}

function ExamAccess({ course, onOpen }: { course: CourseDetail; onOpen: () => void }) {
  const lessonsDone = course.lessonCount > 0 && course.completedLessons === course.lessonCount;
  const exhausted = course.attemptsRemaining === 0;
  return <>
    {!lessonsDone && <p className="text-sm text-slate-600">Completa todas las lecciones para presentar el examen.</p>}
    {exhausted && <p className="text-sm font-semibold text-red-800">Agotaste los tres intentos.</p>}
    <button type="button" disabled={!lessonsDone || exhausted} onClick={onOpen}
      className="rounded-lg bg-slate-900 px-4 py-2 text-sm font-semibold text-white hover:bg-slate-700 disabled:cursor-not-allowed disabled:bg-slate-200 disabled:text-slate-600">
      Presentar examen</button>
  </>;
}
