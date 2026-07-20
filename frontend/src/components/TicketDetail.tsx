import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api, ApiError, type Ticket } from '../api';

export function TicketDetail() {
  const { id } = useParams<{ id: string }>();
  const [ticket, setTicket] = useState<Ticket | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!id) return;

    let cancelled = false;
    setIsLoading(true);
    setError(null);

    api
      .getTicket(id)
      .then((result) => {
        if (!cancelled) setTicket(result);
      })
      .catch((err) => {
        if (cancelled) return;
        setError(
          err instanceof ApiError && err.status === 404
            ? 'Ticket not found.'
            : 'Failed to load ticket.',
        );
      })
      .finally(() => {
        if (!cancelled) setIsLoading(false);
      });

    return () => {
      cancelled = true;
    };
  }, [id]);

  return (
    <div className="mx-auto max-w-3xl px-4 py-8">
      <Link to="/" className="text-sm font-medium text-brand hover:text-brand-dark">
        &larr; Back to tickets
      </Link>

      {isLoading && <p className="mt-6 text-slate-500">Loading…</p>}
      {error && <p className="mt-6 text-red-600">{error}</p>}

      {ticket && (
        <div className="mt-6 rounded-3xl border border-slate-200 bg-white p-8 shadow-sm">
          <div className="flex items-start justify-between gap-4">
            <div>
              <h1 className="font-heading text-3xl font-bold text-slate-800">{ticket.name}</h1>
              <p className="mt-1 text-sm text-slate-500">{ticket.email}</p>
            </div>
            <span className="rounded-full bg-brand/10 px-4 py-1.5 text-sm font-medium text-brand-dark">
              {ticket.status}
            </span>
          </div>

          <p className="mt-4 text-xs text-slate-400">Ticket ID: {ticket.id}</p>

          <div className="mt-6">
            <h2 className="text-base font-medium text-slate-700">Description</h2>
            <p className="mt-1.5 whitespace-pre-wrap text-slate-600">{ticket.description}</p>
          </div>

          {ticket.summary && (
            <div className="mt-6">
              <h2 className="text-base font-medium text-slate-700">Summary</h2>
              <p className="mt-1.5 whitespace-pre-wrap text-slate-600">{ticket.summary}</p>
            </div>
          )}

          {ticket.resolution && (
            <div className="mt-6">
              <h2 className="text-base font-medium text-slate-700">Resolution</h2>
              <p className="mt-1.5 whitespace-pre-wrap text-slate-600">{ticket.resolution}</p>
            </div>
          )}
        </div>
      )}
    </div>
  );
}
