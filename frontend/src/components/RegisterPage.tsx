import { useState } from 'react';
import type { FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../AuthContext';
import { ApiError } from '../api';

export function RegisterPage() {
  const { register } = useAuth();
  const navigate = useNavigate();

  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({});
  const [formError, setFormError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setFormError(null);
    setFieldErrors({});

    if (password !== confirmPassword) {
      setFormError('Passwords do not match.');
      return;
    }

    setIsSubmitting(true);
    try {
      await register({ username, password });
      navigate('/login', { state: { registered: true } });
    } catch (error) {
      if (error instanceof ApiError) {
        setFieldErrors(error.problem.errors ?? {});
        setFormError(error.problem.errors ? null : error.problem.title ?? 'Registration failed.');
      } else {
        setFormError('Registration failed. Please try again.');
      }
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <div className="mx-auto flex max-w-md flex-col px-4 py-16">
      <div className="rounded-3xl border border-slate-200 bg-white p-8 shadow-sm">
        <h1 className="font-heading text-3xl font-bold text-slate-800">Register</h1>

        <form onSubmit={handleSubmit} noValidate className="mt-6 flex flex-col gap-4">
          <div className="flex flex-col gap-1.5">
            <label htmlFor="username" className="text-base font-medium text-slate-700">
              Username
            </label>
            <input
              id="username"
              value={username}
              onChange={(event) => setUsername(event.target.value)}
              minLength={3}
              maxLength={50}
              required
              className="rounded-lg border border-slate-300 px-4 py-2.5 text-slate-800 outline-none focus:border-brand focus:ring-2 focus:ring-brand/30"
            />
            {fieldErrors.Username?.map((message) => (
              <p className="text-sm text-red-600" key={message}>
                {message}
              </p>
            ))}
          </div>

          <div className="flex flex-col gap-1.5">
            <label htmlFor="password" className="text-base font-medium text-slate-700">
              Password
            </label>
            <input
              id="password"
              type="password"
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              minLength={6}
              maxLength={100}
              required
              className="rounded-lg border border-slate-300 px-4 py-2.5 text-slate-800 outline-none focus:border-brand focus:ring-2 focus:ring-brand/30"
            />
            {fieldErrors.Password?.map((message) => (
              <p className="text-sm text-red-600" key={message}>
                {message}
              </p>
            ))}
          </div>

          <div className="flex flex-col gap-1.5">
            <label htmlFor="confirmPassword" className="text-base font-medium text-slate-700">
              Confirm password
            </label>
            <input
              id="confirmPassword"
              type="password"
              value={confirmPassword}
              onChange={(event) => setConfirmPassword(event.target.value)}
              required
              className="rounded-lg border border-slate-300 px-4 py-2.5 text-slate-800 outline-none focus:border-brand focus:ring-2 focus:ring-brand/30"
            />
          </div>

          {formError && <p className="text-sm text-red-600">{formError}</p>}

          <button
            type="submit"
            disabled={isSubmitting}
            className="mt-2 rounded-lg bg-brand px-5 py-2.5 font-heading font-bold text-white transition hover:bg-brand-dark disabled:cursor-not-allowed disabled:opacity-60"
          >
            {isSubmitting ? 'Creating account…' : 'Register'}
          </button>
        </form>

        <p className="mt-6 text-sm text-slate-500">
          Already have an account?{' '}
          <Link to="/login" className="font-medium text-brand hover:text-brand-dark">
            Log in
          </Link>
        </p>
      </div>
    </div>
  );
}
