import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api, ApiError, type Ticket } from '../api';

const STATUS_OPTIONS = ['New', 'In Progress', 'Resolved', 'Closed'];
const PAGE_SIZE = 10;
const SEARCH_DEBOUNCE_MS = 300;

interface TicketsTableProps {
  refreshSignal: number;
}

export function TicketsTable({ refreshSignal }: TicketsTableProps) {
  const [status, setStatus] = useState('');
  const [searchInput, setSearchInput] = useState('');
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);

  const [tickets, setTickets] = useState<Ticket[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const timeout = setTimeout(() => {
      setSearch(searchInput);
      setPage(1);
    }, SEARCH_DEBOUNCE_MS);
    return () => clearTimeout(timeout);
  }, [searchInput]);

  useEffect(() => {
    let cancelled = false;
    setIsLoading(true);
    setError(null);

    api
      .getTickets({ status: status || undefined, search: search || undefined, page, pageSize: PAGE_SIZE })
      .then((result) => {
        if (cancelled) return;
        setTickets(result.items);
        setTotalCount(result.totalCount);
      })
      .catch((err) => {
        if (cancelled) return;
        setError(err instanceof ApiError ? err.problem.title ?? 'Failed to load tickets.' : 'Failed to load tickets.');
      })
      .finally(() => {
        if (!cancelled) setIsLoading(false);
      });

    return () => {
      cancelled = true;
    };
  }, [status, search, page, refreshSignal]);

  const totalPages = Math.max(1, Math.ceil(totalCount / PAGE_SIZE));

  return (
    <div className="mt-8">
      <div className="flex flex-wrap items-center gap-3">
        <select
          value={status}
          onChange={(event) => {
            setStatus(event.target.value);
            setPage(1);
          }}
          className="rounded-lg border border-slate-300 px-4 py-2 text-slate-800 outline-none focus:border-brand focus:ring-2 focus:ring-brand/30"
        >
          <option value="">All statuses</option>
          {STATUS_OPTIONS.map((option) => (
            <option key={option} value={option}>
              {option}
            </option>
          ))}
        </select>

        <input
          type="search"
          value={searchInput}
          onChange={(event) => setSearchInput(event.target.value)}
          placeholder="Search by name or description"
          className="min-w-[16rem] flex-1 rounded-lg border border-slate-300 px-4 py-2 text-slate-800 outline-none focus:border-brand focus:ring-2 focus:ring-brand/30"
        />
      </div>

      {error && <p className="mt-4 text-sm text-red-600">{error}</p>}

      <div className="mt-4 overflow-x-auto rounded-lg border border-slate-200">
        <table className="w-full min-w-[640px] text-left">
          <thead className="bg-slate-50 text-sm text-slate-600">
            <tr>
              <th className="px-4 py-3 font-medium">Name</th>
              <th className="px-4 py-3 font-medium">Status</th>
              <th className="px-4 py-3 font-medium">Description</th>
              <th className="px-4 py-3 font-medium">Summary</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-100">
            {!isLoading && tickets.length === 0 && (
              <tr>
                <td colSpan={4} className="px-4 py-6 text-center text-slate-500">
                  No tickets found.
                </td>
              </tr>
            )}
            {tickets.map((ticket) => (
              <tr key={ticket.id} className="hover:bg-slate-50">
                <td className="px-4 py-3 text-slate-800">
                  <Link to={`/tickets/${ticket.id}`} className="text-brand hover:text-brand-dark hover:underline">
                    {ticket.name}
                  </Link>
                </td>
                <td className="px-4 py-3 text-slate-800">{ticket.status}</td>
                <td className="max-w-xs truncate px-4 py-3 text-slate-600" title={ticket.description}>
                  {ticket.description}
                </td>
                <td className="max-w-xs truncate px-4 py-3 text-slate-600" title={ticket.summary ?? undefined}>
                  {ticket.summary ?? '—'}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <div className="mt-4 flex items-center justify-between text-sm text-slate-600">
        <span>
          {totalCount === 0 ? '0 results' : `Page ${page} of ${totalPages} (${totalCount} results)`}
        </span>
        <div className="flex gap-2">
          <button
            type="button"
            onClick={() => setPage((current) => Math.max(1, current - 1))}
            disabled={page <= 1 || isLoading}
            className="rounded-lg border border-slate-300 px-4 py-2 font-medium text-slate-600 transition hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-50"
          >
            Previous
          </button>
          <button
            type="button"
            onClick={() => setPage((current) => Math.min(totalPages, current + 1))}
            disabled={page >= totalPages || isLoading}
            className="rounded-lg border border-slate-300 px-4 py-2 font-medium text-slate-600 transition hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-50"
          >
            Next
          </button>
        </div>
      </div>
    </div>
  );
}
