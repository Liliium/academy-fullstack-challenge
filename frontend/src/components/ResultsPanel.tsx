import { useCallback, useState } from 'react';
import type { Branch, UserProfile } from '../types/quiz';
import { fetchQuizResults } from '../services/api';
import { RemoteContent } from './RemoteContent';

export function ResultsPanel({ quizId, activeUser, branches }: {
  quizId: number; activeUser: UserProfile; branches: Branch[];
}) {
  const [branchId, setBranchId] = useState<number>();
  const load = useCallback(() => fetchQuizResults(quizId, activeUser.id, branchId), [quizId, activeUser.id, branchId]);
  return <section className="space-y-4 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
    <div className="flex flex-wrap items-center justify-between gap-4">
      <h3 className="text-lg font-semibold">Historial de resultados</h3>
      {activeUser.role === 'AdminCorporativo' && <label className="flex items-center gap-2 text-sm">Sucursal
        <select value={branchId ?? ''} onChange={e => setBranchId(Number(e.target.value) || undefined)}
          className="rounded-lg border border-slate-300 bg-white px-2 py-1.5">
          <option value="">Todas las sucursales</option>
          {branches.map(branch => <option key={branch.id} value={branch.id}>{branch.name}</option>)}
        </select>
      </label>}
    </div>
    <RemoteContent load={load} loading="Cargando resultados…">{rows => rows.length === 0 ?
      <p className="text-sm text-slate-600">Sin respuestas registradas para este perfil o filtro.</p> :
      <div className="overflow-x-auto"><table className="w-full text-left text-sm">
        <thead className="border-b text-slate-600"><tr>
          {['Colaborador', 'Sucursal', 'Fecha local', 'Aciertos', 'Puntaje'].map(title =>
            <th scope="col" className="py-2 pr-4" key={title}>{title}</th>)}
        </tr></thead>
        <tbody className="divide-y divide-slate-100">{rows.map(row => <tr key={row.submissionId}>
          <td className="py-2 pr-4">{row.userName}</td><td className="py-2 pr-4">{row.branchName}</td>
          <td className="py-2 pr-4">{new Date(row.submittedAt).toLocaleString('es-MX')}</td>
          <td className="py-2 pr-4">{row.correctAnswers} / {row.totalQuestions}</td><td>{row.score}%</td>
        </tr>)}</tbody>
      </table></div>}
    </RemoteContent>
  </section>;
}
