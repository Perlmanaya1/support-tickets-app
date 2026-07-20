import { useState } from 'react';
import { NewTicketModal } from './components/NewTicketModal';
import type { Ticket } from './api';
import './App.css';

function App() {
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [confirmation, setConfirmation] = useState<Ticket | null>(null);

  return (
    <div className="page">
      <header className="page-header">
        <h1>Support Tickets</h1>
        <button type="button" className="primary" onClick={() => setIsModalOpen(true)}>
          New Ticket
        </button>
      </header>

      {confirmation && (
        <p className="confirmation-banner">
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
