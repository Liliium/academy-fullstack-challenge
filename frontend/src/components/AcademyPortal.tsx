import { useCallback, useState } from 'react';
import { courses } from '../services/academy';
import { RemoteContent } from './RemoteContent';
import { Progress } from './Progress';
import { CourseScreen } from './CourseScreen';

export function AcademyPortal({ userId }: { userId: number }) {
  const [courseId, setCourseId] = useState<number>();
  const load = useCallback(() => courses(userId), [userId]);
  if (courseId !== undefined) {
    return <CourseScreen userId={userId} courseId={courseId} onBack={() => setCourseId(undefined)} />;
  }
  return <section className="space-y-5">
    <h2 className="text-3xl font-bold tracking-tight text-slate-900">Mis cursos</h2>
    <RemoteContent load={load} loading="Cargando cursos…">{catalog => catalog.length === 0 ?
      <p className="rounded-xl border border-slate-200 bg-white p-6 text-slate-600">Todavía no hay cursos disponibles.</p> :
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">{catalog.map(course =>
        <button type="button" key={course.id} onClick={() => setCourseId(course.id)}
          className="flex flex-col gap-4 rounded-xl border border-slate-200 border-t-4 border-t-sky-700 bg-white p-6 text-left shadow-sm transition hover:border-sky-400 hover:shadow-md">
          <span className="text-xl font-bold leading-tight">{course.title}</span>
          {course.description && <span className="text-sm leading-6 text-slate-600">{course.description}</span>}
          <span className="mt-auto block w-full"><Progress percent={course.progressPercent} completed={course.completedLessons} total={course.lessonCount} /></span>
          <span className="text-sm font-semibold text-sky-800">Abrir curso <span aria-hidden="true">→</span></span>
        </button>)}</div>}
    </RemoteContent>
  </section>;
}
