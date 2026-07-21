import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api, ApiError, type Ticket } from '../api';
import { useAuth } from '../AuthContext';

const STATUS_OPTIONS = ['New', 'In Progress', 'Resolved', 'Closed'];

export function TicketDetail() {
  const { isAuthenticated, logout } = useAuth();
  const { id } = useParams<{ id: string }>();
  const [ticket, setTicket] = useState<Ticket | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [status, setStatus] = useState('');
  const [resolution, setResolution] = useState('');
  const [isSaving, setIsSaving] = useState(false);
  const [saveError, setSaveError] = useState<string | null>(null);
  const [saveSuccess, setSaveSuccess] = useState(false);

  useEffect(() => {
    if (!id) return;

    let cancelled = false;
    setIsLoading(true);
    setError(null);

    api
      .getTicket(id)
      .then((result) => {
        if (cancelled) return;
        setTicket(result);
        setStatus(result.status);
        setResolution(result.resolution);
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

  async function handleSave() {
    if (!id) return;

    setIsSaving(true);
    setSaveError(null);
    setSaveSuccess(false);

    try {
      const updated = await api.updateTicket(id, { status, resolution });
      setTicket(updated);
      setSaveSuccess(true);
    } catch (err) {
      if (err instanceof ApiError && err.status === 401) {
        logout();
        setSaveError('Your session has expired. Please log in again to save changes.');
      } else {
        setSaveError(
          err instanceof ApiError ? err.problem.title ?? 'Failed to save changes.' : 'Failed to save changes.',
        );
      }
    } finally {
      setIsSaving(false);
    }
  }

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

          {saveError && !isAuthenticated && (
            <p className="mt-6 text-sm text-red-600">{saveError}</p>
          )}

          {isAuthenticated ? (
            <div className="mt-6 border-t border-slate-200 pt-6">
              <h2 className="text-base font-medium text-slate-700">Update ticket</h2>

              <div className="mt-3 flex flex-col gap-4">
                <div className="flex flex-col gap-1.5">
                  <label htmlFor="status" className="text-sm font-medium text-slate-600">
                    Status
                  </label>
                  <select
                    id="status"
                    value={status}
                    onChange={(event) => {
                      setStatus(event.target.value);
                      setSaveSuccess(false);
                    }}
                    className="rounded-lg border border-slate-300 px-4 py-2.5 text-slate-800 outline-none focus:border-brand focus:ring-2 focus:ring-brand/30"
                  >
                    {STATUS_OPTIONS.map((option) => (
                      <option key={option} value={option}>
                        {option}
                      </option>
                    ))}
                  </select>
                </div>

                <div className="flex flex-col gap-1.5">
                  <label htmlFor="resolution" className="text-sm font-medium text-slate-600">
                    Resolution
                  </label>
                  <textarea
                    id="resolution"
                    value={resolution}
                    onChange={(event) => {
                      setResolution(event.target.value);
                      setSaveSuccess(false);
                    }}
                    rows={4}
                    className="resize-y rounded-lg border border-slate-300 px-4 py-2.5 text-slate-800 outline-none focus:border-brand focus:ring-2 focus:ring-brand/30"
                  />
                </div>

                {saveError && <p className="text-sm text-red-600">{saveError}</p>}
                {saveSuccess && <p className="text-sm text-emerald-600">Changes saved.</p>}

                <div className="flex justify-end">
                  <button
                    type="button"
                    onClick={handleSave}
                    disabled={isSaving}
                    className="rounded-lg bg-brand px-5 py-2.5 font-heading font-bold text-white transition hover:bg-brand-dark disabled:cursor-not-allowed disabled:opacity-60"
                  >
                    {isSaving ? 'Saving…' : 'Save changes'}
                  </button>
                </div>
              </div>
            </div>
          ) : (
            ticket.resolution && (
              <div className="mt-6 border-t border-slate-200 pt-6">
                <h2 className="text-base font-medium text-slate-700">Resolution</h2>
                <p className="mt-1.5 whitespace-pre-wrap text-slate-600">{ticket.resolution}</p>
              </div>
            )
          )}
        </div>
      )}
    </div>
  );
}
