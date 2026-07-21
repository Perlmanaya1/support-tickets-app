import { useState } from 'react';
import { Link, Route, Routes } from 'react-router-dom';
import { NewTicketModal } from './components/NewTicketModal';
import { TicketDetail } from './components/TicketDetail';
import { TicketsTable } from './components/TicketsTable';
import { LoginPage } from './components/LoginPage';
import { RegisterPage } from './components/RegisterPage';
import { useAuth } from './AuthContext';
import type { Ticket } from './api';

function AuthNav() {
  const { username, isAuthenticated, logout } = useAuth();

  return (
    <div className="mx-auto flex max-w-5xl justify-end px-4 pt-4 text-sm">
      {isAuthenticated ? (
        <div className="flex items-center gap-3 text-slate-600">
          <span>
            Signed in as <strong>{username}</strong>
          </span>
          <button type="button" onClick={logout} className="font-medium text-brand hover:text-brand-dark">
            Log out
          </button>
        </div>
      ) : (
        <Link to="/login" className="font-medium text-brand hover:text-brand-dark">
          Log in
        </Link>
      )}
    </div>
  );
}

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
    <>
      <AuthNav />
      <Routes>
        <Route path="/" element={<TicketsPage />} />
        <Route path="/tickets/:id" element={<TicketDetail />} />
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
      </Routes>
    </>
  );
}

export default App;
