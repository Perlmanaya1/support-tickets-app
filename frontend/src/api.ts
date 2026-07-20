const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5080';

export interface Ticket {
  id: string;
  name: string;
  email: string;
  description: string;
  summary: string | null;
  imageUrl: string | null;
  status: string;
  resolution: string;
  createdAt: string;
  updatedAt: string;
}

export interface CreateTicketRequest {
  name: string;
  email: string;
  description: string;
}

export interface UpdateTicketRequest {
  status: string;
  resolution: string;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface TicketQuery {
  status?: string;
  search?: string;
  page?: number;
  pageSize?: number;
}

export interface ProblemDetails {
  title?: string;
  status?: number;
  errors?: Record<string, string[]>;
}

export class ApiError extends Error {
  constructor(
    public readonly problem: ProblemDetails,
    public readonly status: number,
  ) {
    super(problem.title ?? 'Request failed');
  }
}

async function handleResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    const problem = (await response.json().catch(() => ({}))) as ProblemDetails;
    throw new ApiError(problem, response.status);
  }
  return (await response.json()) as T;
}

export const api = {
  async createTicket(request: CreateTicketRequest): Promise<Ticket> {
    const response = await fetch(`${API_BASE_URL}/tickets`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(request),
    });
    return handleResponse<Ticket>(response);
  },

  async getTickets(query: TicketQuery = {}): Promise<PagedResult<Ticket>> {
    const params = new URLSearchParams();
    if (query.status) params.set('status', query.status);
    if (query.search) params.set('search', query.search);
    params.set('page', String(query.page ?? 1));
    params.set('pageSize', String(query.pageSize ?? 10));

    const response = await fetch(`${API_BASE_URL}/tickets?${params.toString()}`);
    return handleResponse<PagedResult<Ticket>>(response);
  },

  async getTicket(id: string): Promise<Ticket> {
    const response = await fetch(`${API_BASE_URL}/tickets/${id}`);
    return handleResponse<Ticket>(response);
  },

  async updateTicket(id: string, request: UpdateTicketRequest): Promise<Ticket> {
    const response = await fetch(`${API_BASE_URL}/tickets/${id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(request),
    });
    return handleResponse<Ticket>(response);
  },
};
