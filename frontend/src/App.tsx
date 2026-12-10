import { useState } from 'react';
import type { UserProfile } from './types/quiz';
import { fetchBranches, fetchQuizzes, fetchUsers } from './services/api';
import { LegacyPortal } from './components/LegacyPortal';
import { RemoteContent } from './components/RemoteContent';

async function loadDirectory() {
  const [users, branches, quizzes] = await Promise.all([fetchUsers(), fetchBranches(), fetchQuizzes()]);
  return { users, branches, quizzes };
}

export default function App() {
  return <RemoteContent load={loadDirectory} loading="Cargando el portal…">{data => <Portal {...data} />}</RemoteContent>;
}

function Portal({ users, branches, quizzes }: Awaited<ReturnType<typeof loadDirectory>>) {
  const initialUser = users.find(user => user.role === 'Colaborador') ?? users[0];
  const [userId, setUserId] = useState(initialUser?.id);
  const [tab, setTab] = useState<'quizbuilder' | 'academy'>('quizbuilder');
  const user = users.find(profile => profile.id === userId);
  return <>
    <header className="bg-slate-900 px-6 py-4 text-white">
      <div className="mx-auto flex max-w-6xl flex-wrap items-center justify-between gap-4">
        <h1 className="text-lg font-bold">Intranet corporativa</h1>
        <nav aria-label="Módulos" className="flex gap-2">
          {(['quizbuilder', 'academy'] as const).map(module => <button type="button" key={module}
            aria-pressed={tab === module} onClick={() => setTab(module)}
            className="rounded-lg px-3 py-2 text-sm font-semibold text-slate-200 hover:bg-slate-700 aria-pressed:bg-sky-700 aria-pressed:text-white">
            {module === 'quizbuilder' ? 'QuizBuilder' : 'Corporate Academy'}
          </button>)}
        </nav>
        {user && <label className="flex flex-wrap items-center gap-2 text-sm">Perfil activo
          <select value={user.id} onChange={event => setUserId(Number(event.target.value))}
            className="max-w-full rounded-lg border border-slate-600 bg-slate-800 px-2 py-2">
            {users.map(profile => <option key={profile.id} value={profile.id}>{profile.fullName} · {roleNames[profile.role]}</option>)}
          </select>
        </label>}
      </div>
    </header>
    <main className="mx-auto w-full max-w-6xl p-4 md:p-6">
      {!user && <p>No hay perfiles disponibles.</p>}
      {user && tab === 'quizbuilder' && <LegacyPortal user={user} quizzes={quizzes} branches={branches} />}
      {user && tab === 'academy' && <h2>Corporate Academy</h2>}
    </main>
  </>;
}

const roleNames: Record<UserProfile['role'], string> = {
  Colaborador: 'Colaborador', GerenteSucursal: 'Gerente de sucursal', AdminCorporativo: 'Administrador corporativo',
};
