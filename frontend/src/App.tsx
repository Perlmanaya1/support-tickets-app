import { useState } from 'react';
import { Route, Routes } from 'react-router-dom';
import { NewTicketModal } from './components/NewTicketModal';
import { TicketDetail } from './components/TicketDetail';
import { TicketsTable } from './components/TicketsTable';
import type { Ticket } from './api';

function TicketsPage() {
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [confirmation, setConfirmation] = useState<Ticket | null>(null);
  const [refreshSignal, setRefreshSignal] = useState(0);

  return (
    <div className="mx-auto max-w-5xl px-4 py-8">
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

      <TicketsTable refreshSignal={refreshSignal} />

      {isModalOpen && (
        <NewTicketModal
          onClose={() => setIsModalOpen(false)}
          onCreated={(ticket) => {
            setConfirmation(ticket);
            setIsModalOpen(false);
            setRefreshSignal((current) => current + 1);
          }}
        />
      )}
    </div>
  );
}

function App() {
  return (
    <Routes>
      <Route path="/" element={<TicketsPage />} />
      <Route path="/tickets/:id" element={<TicketDetail />} />
    </Routes>
  );
}

export default App;
