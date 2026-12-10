import { useEffect, useState, type ReactNode } from 'react';
import { errorMessage } from '../services/api';

type Result<T> = { value: T } | { error: string };
type Loader<T> = () => Promise<T>;

export function RemoteContent<T>({ load, children, loading = 'Cargando…' }: {
  load: Loader<T>;
  children: (data: T) => ReactNode;
  loading?: string;
}) {
  const [retryId, setRetryId] = useState(0);
  const [last, setLast] = useState<{ load: Loader<T>; retryId: number; result: Result<T> }>();
  useEffect(() => {
    let active = true;
    const finish = (result: Result<T>) => {
      if (active) setLast({ load, retryId, result });
    };
    load().then(value => finish({ value }), error => finish({ error: errorMessage(error) }));
    return () => { active = false; };
  }, [load, retryId]);

  if (!last || last.load !== load || last.retryId !== retryId) {
    return <p role="status" className="py-4 text-sm text-slate-600">{loading}</p>;
  }
  if ('error' in last.result) {
    return <div role="alert" className="rounded-lg border border-red-200 bg-red-50 p-4 text-sm text-red-800">
      {last.result.error}
      <button type="button" className="ml-3 font-semibold underline" onClick={() => setRetryId(v => v + 1)}>Reintentar</button>
    </div>;
  }
  return <>{children(last.result.value)}</>;
}
