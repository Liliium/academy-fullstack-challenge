import { useState } from 'react';
import type { UserProfile, Branch } from './types/quiz';
import { fetchBranches, fetchQuizzes, fetchUsers } from './services/api';
import { LegacyPortal } from './components/LegacyPortal';
import { RemoteContent } from './components/RemoteContent';
import { AcademyPortal } from './components/AcademyPortal';
import { CompliancePanel } from './components/CompliancePanel';

const modules = { quizbuilder: 'QuizBuilder', academy: 'Corporate Academy' } as const;
type Module = keyof typeof modules;

async function loadDirectory() {
  const [users, branches] = await Promise.all([fetchUsers(), fetchBranches()]);
  return { users, branches };
}

export default function App() {
  return <RemoteContent load={loadDirectory} loading="Cargando el portal…">{data => <Portal {...data} />}</RemoteContent>;
}

function Portal({ users, branches }: Awaited<ReturnType<typeof loadDirectory>>) {
  const initialUser = users.find(user => user.role === 'Colaborador') ?? users[0];
  const [userId, setUserId] = useState(initialUser?.id);
  const [tab, setTab] = useState<Module>('quizbuilder');
  const user = users.find(profile => profile.id === userId);
  return <>
    <header className="bg-slate-900 px-6 py-4 text-white">
      <div className="mx-auto flex max-w-6xl flex-wrap items-center justify-between gap-4">
        <h1 className="text-lg font-bold">Intranet corporativa</h1>
        <nav aria-label="Módulos" className="flex gap-2">
          {(['quizbuilder', 'academy'] as const).map(module => <button type="button" key={module}
            aria-pressed={tab === module} onClick={() => setTab(module)}
            className="rounded-lg px-3 py-2 text-sm font-semibold text-slate-200 hover:bg-slate-700 aria-pressed:bg-sky-700 aria-pressed:text-white">
            {modules[module]}
          </button>)}
        </nav>
        {user && <ProfileSelector users={users} userId={user.id} onSelect={setUserId} />}
      </div>
    </header>
    <main className="mx-auto w-full max-w-6xl p-4 md:p-6">
      {user ? <ActiveModule tab={tab} user={user} branches={branches} /> : <p>No hay perfiles disponibles.</p>}
    </main>
  </>;
}

function ActiveModule({ tab, user, branches }: { tab: Module; user: UserProfile; branches: Branch[] }) {
  if (tab === 'quizbuilder') {
    return <RemoteContent load={fetchQuizzes}>{quizzes => <LegacyPortal user={user} quizzes={quizzes} branches={branches} />}</RemoteContent>;
  }
  return user.role === 'Colaborador' ?
    <AcademyPortal key={user.id} userId={user.id} /> :
    <CompliancePanel key={user.id} user={user} branches={branches} />;
}

const roleNames: Record<UserProfile['role'], string> = {
  Colaborador: 'Colaborador', GerenteSucursal: 'Gerente de sucursal', AdminCorporativo: 'Administrador corporativo',
};

function ProfileSelector({ users, userId, onSelect }: { users: UserProfile[]; userId: number; onSelect: (id: number) => void }) {
  return <label className="flex flex-wrap items-center gap-2 text-sm">Perfil activo
    <select value={userId} onChange={event => onSelect(Number(event.target.value))}
      className="max-w-full rounded-lg border border-slate-600 bg-slate-800 px-2 py-2">
      {users.map(profile => <option key={profile.id} value={profile.id}>{profile.fullName} · {roleNames[profile.role]}</option>)}
    </select>
  </label>;
}
