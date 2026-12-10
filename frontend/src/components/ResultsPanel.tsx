import React, { useEffect, useState } from 'react';
import { Branch, QuizResultRow, UserProfile } from '../types/quiz';
import { fetchQuizResults } from '../services/api';

interface ResultsPanelProps {
  quizId: number;
  activeUser: UserProfile;
  branches: Branch[];
}

export const ResultsPanel: React.FC<ResultsPanelProps> = ({
  quizId,
  activeUser,
  branches,
}) => {
  const [selectedBranch, setSelectedBranch] = useState<string>('');
  const [rows, setRows] = useState<QuizResultRow[]>([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    setLoading(true);
    const branchParam = selectedBranch ? Number(selectedBranch) : undefined;
    fetchQuizResults(quizId, activeUser.id, branchParam)
      .then(setRows)
      .catch(console.error)
      .finally(() => setLoading(false));
  }, [quizId, activeUser.id, selectedBranch]);

  return (
    <div className="bg-white p-6 rounded-xl shadow-sm border border-slate-200 space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <h3 className="text-lg font-semibold text-slate-800">Historial de Resultados (Legado)</h3>
        <select
          value={selectedBranch}
          onChange={(e) => setSelectedBranch(e.target.value)}
          className="text-sm border border-slate-300 rounded-lg px-3 py-1.5 bg-white"
        >
          <option value="">Todas las sucursales</option>
          {branches.map((b) => (
            <option key={b.id} value={b.id}>
              {b.name}
            </option>
          ))}
        </select>
      </div>

      {loading ? (
        <p className="text-sm text-slate-500">Cargando resultados...</p>
      ) : rows.length === 0 ? (
        <p className="text-sm text-slate-500">Sin respuestas registradas para este filtro.</p>
      ) : (
        <div className="overflow-x-auto">
          <table className="w-full text-sm text-left border-collapse">
            <thead>
              <tr className="border-b border-slate-200 text-slate-500">
                <th className="py-2 pr-4">Colaborador</th>
                <th className="py-2 pr-4">Sucursal</th>
                <th className="py-2 pr-4">Fecha (UTC)</th>
                <th className="py-2 pr-4">Aciertos</th>
                <th className="py-2">Puntaje</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {rows.map((r) => (
                <tr key={r.submissionId}>
                  <td className="py-2.5 pr-4 font-medium text-slate-800">{r.userName}</td>
                  <td className="py-2.5 pr-4 text-slate-600">{r.branchName}</td>
                  <td className="py-2.5 pr-4 text-slate-500">
                    {new Date(r.submittedAt).toLocaleString()}
                  </td>
                  <td className="py-2.5 pr-4">
                    {r.correctAnswers} / {r.totalQuestions}
                  </td>
                  <td className="py-2.5 font-semibold text-sky-700">{r.score}%</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
};
