import { useState } from 'react';
import { NewTicketModal } from './components/NewTicketModal';
import type { Ticket } from './api';

function App() {
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [confirmation, setConfirmation] = useState<Ticket | null>(null);

  return (
    <div className="mx-auto max-w-3xl px-4 py-8">
      <header className="flex items-center justify-between">
        <h1 className="font-heading text-3xl font-bold text-slate-800">Support Tickets</h1>
        <button
          type="button"
          className="rounded-lg bg-brand px-5 py-2.5 font-heading font-bold text-white transition hover:bg-brand-dark"
          onClick={() => setIsModalOpen(true)}
        >
          New Ticket
        </button>
      </header>

      {confirmation && (
        <p className="mt-4 rounded-lg border border-emerald-300 bg-emerald-50 px-4 py-3 text-emerald-800">
          Ticket submitted! Your tracking ID is <strong>{confirmation.id}</strong>.
        </p>
      )}

      {isModalOpen && (
        <NewTicketModal
          onClose={() => setIsModalOpen(false)}
          onCreated={(ticket) => {
            setConfirmation(ticket);
            setIsModalOpen(false);
          }}
        />
      )}
    </div>
  );
}

export default App;
