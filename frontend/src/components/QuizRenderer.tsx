import React, { useState } from 'react';
import { QuizDetail } from '../types/quiz';
import { submitQuizAnswers } from '../services/api';

interface QuizRendererProps {
  quiz: QuizDetail;
  activeUserId: number;
  onSubmitted?: () => void;
}

export const QuizRenderer: React.FC<QuizRendererProps> = ({
  quiz,
  activeUserId,
  onSubmitted,
}) => {
  const [selected, setSelected] = useState<Record<number, number>>({});
  const [submitting, setSubmitting] = useState(false);
  const [feedback, setFeedback] = useState<{ text: string; ok: boolean } | null>(null);

  const handleSelect = (questionId: number, optionId: number) => {
    setSelected((prev) => ({ ...prev, [questionId]: optionId }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    setFeedback(null);
    try {
      const payload = Object.entries(selected).map(([qId, optId]) => ({
        questionId: Number(qId),
        selectedOptionId: optId,
      }));
      const res = await submitQuizAnswers(quiz.id, activeUserId, payload);
      setFeedback({ text: res.message, ok: true });
      onSubmitted?.();
    } catch (err) {
      setFeedback({ text: err instanceof Error ? err.message : 'Ocurrió un error', ok: false });
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <form onSubmit={handleSubmit} className="space-y-6 bg-white p-6 rounded-xl shadow-sm border border-slate-200">
      <div className="border-b border-slate-100 pb-4">
        <span className="inline-block text-xs font-semibold uppercase tracking-wide px-2.5 py-0.5 rounded bg-sky-100 text-sky-800 mb-2">
          {quiz.quizType}
        </span>
        <h2 className="text-xl font-bold text-slate-800">{quiz.title}</h2>
        {quiz.description && <p className="text-sm text-slate-500 mt-1">{quiz.description}</p>}
      </div>

      <div className="space-y-5">
        {quiz.questions.map((q, idx) => (
          <div key={q.id} className="p-4 rounded-lg bg-slate-50 border border-slate-200">
            <p className="font-medium text-slate-800 mb-3">
              {idx + 1}. {q.prompt}
            </p>
            <div className="space-y-2">
              {q.options.map((opt) => (
                <label
                  key={opt.id}
                  className="flex items-center gap-3 p-2.5 rounded-md bg-white border border-slate-200 hover:border-sky-400 cursor-pointer transition"
                >
                  <input
                    type="radio"
                    name={`question-${q.id}`}
                    checked={selected[q.id] === opt.id}
                    onChange={() => handleSelect(q.id, opt.id)}
                    className="h-4 w-4 text-sky-600"
                    required
                  />
                  <span className="text-sm text-slate-700">{opt.optionText}</span>
                </label>
              ))}
            </div>
          </div>
        ))}
      </div>

      {feedback && (
        <div role={feedback.ok ? 'status' : 'alert'} className={feedback.ok ? 'p-3 rounded-lg bg-emerald-50 text-emerald-800' : 'p-3 rounded-lg bg-red-50 text-red-800'}>
          {feedback.text}
        </div>
      )}

      <button
        type="submit"
        disabled={submitting}
        className="px-5 py-2.5 rounded-lg bg-sky-600 hover:bg-sky-700 disabled:bg-slate-400 text-white font-medium text-sm transition"
      >
        {submitting ? 'Enviando...' : 'Enviar respuestas'}
      </button>
    </form>
  );
};
