import { useCallback, useState } from 'react';
import type { Branch, UserProfile } from '../types/quiz';
import type { ComplianceRow, ComplianceStatus } from '../types/academy';
import { compliance } from '../services/academy';
import { RemoteContent } from './RemoteContent';

const statusStyles: Record<ComplianceStatus, string> = {
  Pendiente: 'bg-slate-100 text-slate-700',
  'En progreso': 'bg-sky-100 text-sky-900',
  Aprobado: 'bg-emerald-100 text-emerald-900',
  Reprobado: 'bg-red-100 text-red-900',
};

export function CompliancePanel({ user, branches }: { user: UserProfile; branches: Branch[] }) {
  const [branchId, setBranchId] = useState<number>();
  const load = useCallback(() => compliance(user.id, branchId), [user.id, branchId]);
  return <section className="space-y-5">
    <div className="flex flex-wrap items-end justify-between gap-4">
      <div><h2 className="text-3xl font-bold tracking-tight">Cumplimiento</h2>
        {user.role === 'GerenteSucursal' && <p className="mt-1 text-slate-600">{user.branchName}</p>}</div>
      {user.role === 'AdminCorporativo' && <label className="space-y-1 text-sm font-semibold">
        <span className="block">Filtrar por sucursal</span>
        <select value={branchId ?? ''} onChange={e => setBranchId(Number(e.target.value) || undefined)}
          className="rounded-lg border border-slate-300 bg-white px-3 py-2">
          <option value="">Todas las sucursales</option>
          {branches.map(branch => <option key={branch.id} value={branch.id}>{branch.name}</option>)}
        </select>
      </label>}
    </div>
    <RemoteContent load={load} loading="Cargando cumplimiento…">{report => <>
      <dl className="grid gap-3 sm:grid-cols-3">
        <Metric title="Colaboradores" value={report.totalEmployees.toString()} />
        <Metric title="Cursos completados" value={`${report.completionPercent}%`} />
        <Metric title="Calificación promedio" value={report.averageScore === null ? 'Sin calificaciones' : `${report.averageScore}%`} />
      </dl>
      <ComplianceTable rows={report.rows} />
    </>}</RemoteContent>
  </section>;
}

function Metric({ title, value }: { title: string; value: string }) {
  return <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
    <dt className="text-sm font-medium text-slate-600">{title}</dt>
    <dd className="mt-2 text-2xl font-bold tabular-nums text-sky-900">{value}</dd>
  </div>;
}

function ComplianceTable({ rows }: { rows: ComplianceRow[] }) {
  return <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
    <h3 className="mb-4 text-lg font-bold">Estatus por colaborador y curso</h3>
    {rows.length === 0 ? <p className="text-sm text-slate-600">Sin cursos asignados a colaboradores de esta selección.</p> :
      <div className="overflow-x-auto"><table className="w-full text-left text-sm">
        <thead className="border-b text-slate-600"><tr>
          {['Colaborador', 'Sucursal', 'Curso', 'Estatus', 'Calificación'].map(title => <th key={title} scope="col" className="py-2 pr-4">{title}</th>)}
        </tr></thead>
        <tbody className="divide-y divide-slate-100">{rows.map(row =>
          <tr key={`${row.userId}-${row.courseId}`}>
            <th scope="row" className="py-3 pr-4 font-semibold">{row.userName}</th><td className="py-3 pr-4">{row.branchName}</td>
            <td className="py-3 pr-4">{row.courseTitle}</td><td className="py-3 pr-4"><span className={`whitespace-nowrap rounded px-2 py-1 ${statusStyles[row.status]}`}>{row.status}</span></td>
            <td className="py-3 tabular-nums">{row.score === null ? '—' : `${row.score}%`}</td></tr>)}</tbody>
      </table></div>}
  </div>;
}
