import { useCallback, useState } from 'react';
import { fetchQuizDetail, submitQuizAnswers } from '../services/api';
import type { Branch, QuizSummary, UserProfile } from '../types/quiz';
import { QuizRenderer } from './QuizRenderer';
import { ResultsPanel } from './ResultsPanel';
import { RemoteContent } from './RemoteContent';

export function LegacyPortal({ quizzes, user, branches }: { quizzes: QuizSummary[]; user: UserProfile; branches: Branch[] }) {
  const [selectedId, setSelectedId] = useState<number>();
  return <div className="grid items-start gap-6 lg:grid-cols-3">
    <aside className="space-y-3">
      <h2 className="text-lg font-semibold">Cuestionarios disponibles</h2>
      {quizzes.length === 0 && <p className="text-sm text-slate-600">Sin cuestionarios activos.</p>}
      {quizzes.map(quiz => <button key={quiz.id} type="button" onClick={() => setSelectedId(quiz.id)}
        aria-pressed={selectedId === quiz.id}
        className="w-full rounded-xl border border-slate-200 bg-white p-4 text-left hover:border-sky-400 aria-pressed:border-sky-600 aria-pressed:bg-sky-50">
        <span className="block text-sm text-slate-600">{quiz.quizType === 'Survey' ? 'Encuesta' : 'Examen'} · {quiz.questionCount} preguntas</span>
        <span className="mt-1 block font-semibold">{quiz.title}</span>
      </button>)}
    </aside>
    <section className="space-y-5 lg:col-span-2">
      {selectedId === undefined ? <p className="rounded-xl border border-dashed border-slate-300 p-8 text-slate-600">
        Selecciona un cuestionario para consultar sus preguntas e historial.</p> :
        <LegacyQuiz key={`${selectedId}-${user.id}`} quizId={selectedId} user={user} branches={branches} />}
    </section>
  </div>;
}

function LegacyQuiz({ quizId, user, branches }: { quizId: number; user: UserProfile; branches: Branch[] }) {
  const [revision, setRevision] = useState(0);
  const load = useCallback(() => fetchQuizDetail(quizId, user.id), [quizId, user.id]);
  return <RemoteContent load={load}>{quiz => <>
    {quiz.quizType === 'Survey' ?
      <QuizRenderer quiz={quiz} mode="survey" onSubmit={async answers => {
        const receipt = await submitQuizAnswers(quiz.id, user.id, answers);
        setRevision(n => n + 1);
        return receipt.message;
      }} /> :
      <p className="rounded-xl border border-sky-200 bg-sky-50 p-4">El examen final se presenta desde su curso en Corporate Academy.</p>}
    <ResultsPanel key={revision} quizId={quizId} activeUser={user} branches={branches} />
  </>}</RemoteContent>;
}
