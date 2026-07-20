import { useState } from 'react';
import type { FormEvent } from 'react';
import { api, ApiError, type Ticket } from '../api';
import './NewTicketModal.css';

interface NewTicketModalProps {
  onClose: () => void;
  onCreated: (ticket: Ticket) => void;
}

export function NewTicketModal({ onClose, onCreated }: NewTicketModalProps) {
  const [name, setName] = useState('');
  const [email, setEmail] = useState('');
  const [description, setDescription] = useState('');
  const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({});
  const [formError, setFormError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setFormError(null);
    setFieldErrors({});
    setIsSubmitting(true);

    try {
      const ticket = await api.createTicket({ name, email, description });
      onCreated(ticket);
    } catch (error) {
      if (error instanceof ApiError) {
        setFieldErrors(error.problem.errors ?? {});
        setFormError(error.problem.errors ? null : error.problem.title ?? 'Failed to create ticket.');
      } else {
        setFormError('Failed to create ticket. Please try again.');
      }
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <div className="modal-overlay" role="dialog" aria-modal="true" aria-labelledby="new-ticket-title">
      <div className="modal">
        <div className="modal-header">
          <h2 id="new-ticket-title">New Ticket</h2>
          <button type="button" className="modal-close" onClick={onClose} aria-label="Close">
            &times;
          </button>
        </div>

        <form onSubmit={handleSubmit} noValidate>
          <div className="form-field">
            <label htmlFor="name">Full Name</label>
            <input
              id="name"
              value={name}
              onChange={(event) => setName(event.target.value)}
              maxLength={100}
              required
            />
            {fieldErrors.Name?.map((message) => (
              <p className="field-error" key={message}>
                {message}
              </p>
            ))}
          </div>

          <div className="form-field">
            <label htmlFor="email">Email Address</label>
            <input
              id="email"
              type="email"
              value={email}
              onChange={(event) => setEmail(event.target.value)}
              required
            />
            {fieldErrors.Email?.map((message) => (
              <p className="field-error" key={message}>
                {message}
              </p>
            ))}
          </div>

          <div className="form-field">
            <label htmlFor="description">Issue Description</label>
            <textarea
              id="description"
              value={description}
              onChange={(event) => setDescription(event.target.value)}
              minLength={10}
              maxLength={2000}
              rows={5}
              required
            />
            {fieldErrors.Description?.map((message) => (
              <p className="field-error" key={message}>
                {message}
              </p>
            ))}
          </div>

          {formError && <p className="form-error">{formError}</p>}

          <div className="modal-actions">
            <button type="button" onClick={onClose} disabled={isSubmitting}>
              Cancel
            </button>
            <button type="submit" className="primary" disabled={isSubmitting}>
              {isSubmitting ? 'Submitting…' : 'Submit Ticket'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
