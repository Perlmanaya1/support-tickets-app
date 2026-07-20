import { useState } from 'react';
import type { FormEvent } from 'react';
import { api, ApiError, type Ticket } from '../api';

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
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/40 p-4"
      role="dialog"
      aria-modal="true"
      aria-labelledby="new-ticket-title"
    >
      <div className="w-full max-w-md rounded-3xl bg-white p-8 shadow-xl">
        <div className="mb-6 flex items-center justify-between">
          <h2 id="new-ticket-title" className="font-heading text-4xl font-bold text-slate-800">
            New Ticket
          </h2>
          <button
            type="button"
            className="text-2xl leading-none text-slate-400 transition hover:text-slate-600"
            onClick={onClose}
            aria-label="Close"
          >
            &times;
          </button>
        </div>

        <form onSubmit={handleSubmit} noValidate className="flex flex-col gap-4">
          <div className="flex flex-col gap-1.5">
            <label htmlFor="name" className="text-base font-medium text-slate-700">
              Name
            </label>
            <input
              id="name"
              value={name}
              onChange={(event) => setName(event.target.value)}
              maxLength={100}
              required
              className="rounded-lg border border-slate-300 px-4 py-2.5 text-slate-800 outline-none focus:border-brand focus:ring-2 focus:ring-brand/30"
            />
            {fieldErrors.Name?.map((message) => (
              <p className="text-sm text-red-600" key={message}>
                {message}
              </p>
            ))}
          </div>

          <div className="flex flex-col gap-1.5">
            <label htmlFor="email" className="text-base font-medium text-slate-700">
              Email address
            </label>
            <input
              id="email"
              type="email"
              value={email}
              onChange={(event) => setEmail(event.target.value)}
              required
              className="rounded-lg border border-slate-300 px-4 py-2.5 text-slate-800 outline-none focus:border-brand focus:ring-2 focus:ring-brand/30"
            />
            {fieldErrors.Email?.map((message) => (
              <p className="text-sm text-red-600" key={message}>
                {message}
              </p>
            ))}
          </div>

          <div className="flex flex-col gap-1.5">
            <label htmlFor="description" className="text-base font-medium text-slate-700">
              Description
            </label>
            <textarea
              id="description"
              value={description}
              onChange={(event) => setDescription(event.target.value)}
              minLength={10}
              maxLength={2000}
              rows={4}
              required
              className="resize-y rounded-lg border border-slate-300 px-4 py-2.5 text-slate-800 outline-none focus:border-brand focus:ring-2 focus:ring-brand/30"
            />
            {fieldErrors.Description?.map((message) => (
              <p className="text-sm text-red-600" key={message}>
                {message}
              </p>
            ))}
          </div>

          {formError && <p className="text-sm text-red-600">{formError}</p>}

          <div className="mt-2 flex justify-end gap-3">
            <button
              type="button"
              onClick={onClose}
              disabled={isSubmitting}
              className="rounded-lg border border-slate-300 px-5 py-2.5 font-medium text-slate-600 transition hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-60"
            >
              Cancel
            </button>
            <button
              type="submit"
              disabled={isSubmitting}
              className="rounded-lg bg-brand px-5 py-2.5 font-heading font-bold text-white transition hover:bg-brand-dark disabled:cursor-not-allowed disabled:opacity-60"
            >
              {isSubmitting ? 'Submitting…' : 'Submit'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
