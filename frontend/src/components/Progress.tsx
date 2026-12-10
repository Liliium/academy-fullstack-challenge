export function Progress({ percent, completed, total }: { percent: number; completed: number; total: number }) {
  return <span className="block">
    <span className="mb-1.5 flex items-center justify-between gap-3 text-sm">
      <span className="text-slate-600">{completed} de {total} lecciones</span>
      <span className="font-bold tabular-nums text-sky-800">{percent}%</span>
    </span>
    <progress aria-label="Progreso de lecciones" value={percent} max={100}
      className="block h-2 w-full appearance-none overflow-hidden rounded-full bg-slate-200 [&::-webkit-progress-bar]:bg-slate-200 [&::-webkit-progress-value]:rounded-full [&::-webkit-progress-value]:bg-sky-700 [&::-moz-progress-bar]:bg-sky-700" />
  </span>;
}
