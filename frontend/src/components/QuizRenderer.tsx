import { useState, type FormEvent } from 'react';
import type { QuizAnswer, QuizDetail } from '../types/quiz';
import { errorMessage } from '../services/api';
import { Feedback, type Notice } from './Feedback';

const labels = {
  survey: { title: 'Encuesta', submit: 'Enviar respuestas' },
  exam: { title: 'Examen final', submit: 'Entregar examen' },
};

interface QuizRendererProps {
  quiz: QuizDetail;
  mode: 'survey' | 'exam';
  onSubmit: (answers: QuizAnswer[]) => Promise<string>;
}

export function QuizRenderer({ quiz, mode, onSubmit }: QuizRendererProps) {
  const [selected, setSelected] = useState<Record<number, number>>({});
  const [submitting, setSubmitting] = useState(false);
  const [feedback, setFeedback] = useState<Notice>();

  async function submit(event: FormEvent) {
    event.preventDefault();
    setSubmitting(true);
    setFeedback(undefined);
    try {
      const answers = quiz.questions.map(q => ({ questionId: q.id, selectedOptionId: selected[q.id] }));
      const message = await onSubmit(answers);
      setFeedback({ text: message, ok: true });
    } catch (error) {
      setFeedback({ text: errorMessage(error), ok: false });
    } finally {
      setSubmitting(false);
    }
  }

  return <form onSubmit={submit} className="space-y-6 rounded-xl border border-slate-200 bg-white p-5 shadow-sm md:p-7">
    <div className="border-b border-slate-200 pb-4">
      <span className="text-sm font-semibold text-sky-800">{labels[mode].title}</span>
      <h2 className="mt-1 text-xl font-bold">{quiz.title}</h2>
      {quiz.description && <p className="mt-1 text-sm text-slate-600">{quiz.description}</p>}
    </div>
    {quiz.questions.map((question, index) => <fieldset key={question.id} disabled={submitting} className="space-y-2">
      <legend className="mb-2 font-semibold">{index + 1}. {question.prompt}</legend>
      {question.options.map(option => <label key={option.id}
        className="flex cursor-pointer items-center gap-3 rounded-lg border border-slate-200 p-3 text-sm hover:bg-sky-50 has-[:checked]:border-sky-600 has-[:checked]:bg-sky-50">
        <input type="radio" name={`question-${question.id}`} required checked={selected[question.id] === option.id}
          onChange={() => setSelected(values => ({ ...values, [question.id]: option.id }))} className="h-4 w-4 accent-sky-700" />
        {option.optionText}
      </label>)}
    </fieldset>)}
    <Feedback notice={feedback} />
    <button type="submit" disabled={submitting || quiz.questions.length === 0}
      className="rounded-lg bg-sky-700 px-5 py-2.5 text-sm font-semibold text-white hover:bg-sky-800 disabled:opacity-50">
      {submitting ? 'Enviando…' : labels[mode].submit}
    </button>
  </form>;
}
