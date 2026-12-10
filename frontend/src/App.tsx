import React, { useEffect, useState } from 'react';
import { Branch, QuizDetail, QuizSummary, UserProfile } from './types/quiz';
import { fetchBranches, fetchQuizDetail, fetchQuizzes, fetchUsers } from './services/api';
import { QuizRenderer } from './components/QuizRenderer';
import { ResultsPanel } from './components/ResultsPanel';

type ActiveTab = 'quizbuilder' | 'academy';

export default function App() {
  const [users, setUsers] = useState<UserProfile[]>([]);
  const [branches, setBranches] = useState<Branch[]>([]);
  const [activeUser, setActiveUser] = useState<UserProfile | null>(null);
  const [quizzes, setQuizzes] = useState<QuizSummary[]>([]);
  const [selectedQuiz, setSelectedQuiz] = useState<QuizDetail | null>(null);
  const [activeTab, setActiveTab] = useState<ActiveTab>('quizbuilder');
  const [refreshKey, setRefreshKey] = useState(0);

  useEffect(() => {
    Promise.all([fetchUsers(), fetchBranches(), fetchQuizzes()])
      .then(([uList, bList, qList]) => {
        setUsers(uList);
        setBranches(bList);
        setQuizzes(qList);
        if (uList.length > 0) setActiveUser(uList[3] ?? uList[0]); // Default: Colaborador
      })
      .catch(console.error);
  }, []);

  const handleOpenQuiz = async (quizId: number) => {
    const detail = await fetchQuizDetail(quizId);
    setSelectedQuiz(detail);
  };

  return (
    <div className="min-h-screen flex flex-col">
      <header className="bg-slate-900 text-white px-6 py-4 shadow">
        <div className="max-w-6xl mx-auto flex flex-wrap items-center justify-between gap-4">
          <div className="flex items-center gap-6">
            <div>
              <h1 className="text-lg font-bold tracking-tight">Intranet Intranet Corporativa</h1>
              <p className="text-xs text-slate-400">Portal Operativo & CapacitaciÃ³n</p>
            </div>
            <nav className="flex gap-2">
              <button
                onClick={() => setActiveTab('quizbuilder')}
                className={`px-3 py-1.5 rounded-md text-sm font-medium transition ${
                  activeTab === 'quizbuilder'
                    ? 'bg-sky-600 text-white'
                    : 'text-slate-300 hover:bg-slate-800'
                }`}
              >
                QuizBuilder (Legado)
              </button>
              <button
                onClick={() => setActiveTab('academy')}
                className={`px-3 py-1.5 rounded-md text-sm font-medium transition ${
                  activeTab === 'academy'
                    ? 'bg-sky-600 text-white'
                    : 'text-slate-300 hover:bg-slate-800'
                }`}
              >
                Corporate Academy
              </button>
            </nav>
          </div>

          {activeUser && (
            <div className="flex items-center gap-2 text-sm">
              <span className="text-slate-400">Usuario activo:</span>
              <select
                value={activeUser.id}
                onChange={(e) => {
                  const found = users.find((u) => u.id === Number(e.target.value));
                  if (found) setActiveUser(found);
                }}
                className="bg-slate-800 text-white border border-slate-700 rounded-md px-2.5 py-1 text-xs"
              >
                {users.map((u) => (
                  <option key={u.id} value={u.id}>
                    {u.fullName} â€” [{u.role}]
                  </option>
                ))}
              </select>
            </div>
          )}
        </div>
      </header>

      <main className="max-w-6xl w-full mx-auto p-6 flex-1">
        {activeTab === 'quizbuilder' && activeUser && (
          <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
            <aside className="space-y-3">
              <h2 className="text-sm font-semibold uppercase tracking-wide text-slate-500">
                Cuestionarios disponibles
              </h2>
              {quizzes.map((q) => (
                <button
                  key={q.id}
                  onClick={() => handleOpenQuiz(q.id)}
                  className={`w-full text-left p-4 rounded-xl border transition ${
                    selectedQuiz?.id === q.id
                      ? 'bg-sky-50 border-sky-400 shadow-sm'
                      : 'bg-white border-slate-200 hover:border-slate-300'
                  }`}
                >
                  <div className="flex items-center justify-between">
                    <span className="text-xs font-semibold text-sky-700">{q.quizType}</span>
                    <span className="text-xs text-slate-400">{q.questionCount} preguntas</span>
                  </div>
                  <p className="font-semibold text-slate-800 mt-1">{q.title}</p>
                </button>
              ))}
            </aside>

            <section className="lg:col-span-2 space-y-6">
              {selectedQuiz ? (
                <>
                  <QuizRenderer
                    quiz={selectedQuiz}
                    activeUserId={activeUser.id}
                    onSubmitted={() => setRefreshKey((k) => k + 1)}
                  />
                  <ResultsPanel
                    key={`${selectedQuiz.id}-${refreshKey}`}
                    quizId={selectedQuiz.id}
                    activeUser={activeUser}
                    branches={branches}
                  />
                </>
              ) : (
                <div className="bg-white p-10 rounded-xl border border-dashed border-slate-300 text-center text-slate-500">
                  Selecciona un cuestionario a la izquierda para responder o consultar resultados.
                </div>
              )}
            </section>
          </div>
        )}

        {activeTab === 'academy' && (
          <div className="bg-white p-10 rounded-xl border border-dashed border-sky-300 text-center space-y-2">
            <h2 className="text-xl font-bold text-slate-800">MÃ³dulo Corporate Academy</h2>
            <p className="text-sm text-slate-500 max-w-lg mx-auto">
              Construye aquÃ­ el catÃ¡logo de cursos, lecciones secuenciales, examen final reutilizando
              QuizRenderer y el panel de cumplimiento por sucursal.
            </p>
          </div>
        )}
      </main>
    </div>
  );
}

