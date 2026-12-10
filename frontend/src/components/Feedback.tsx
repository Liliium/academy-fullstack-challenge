export type Notice = { text: string; ok: boolean };

export function Feedback({ notice }: { notice?: Notice }) {
  if (!notice) return null;
  return <p role={notice.ok ? 'status' : 'alert'} className={notice.ok ?
    'rounded-lg border border-sky-200 bg-sky-50 p-3 text-sky-900' :
    'rounded-lg border border-red-200 bg-red-50 p-3 text-red-800'}>{notice.text}</p>;
}
