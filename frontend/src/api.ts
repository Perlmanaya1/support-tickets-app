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

export interface RegisterRequest {
  username: string;
  password: string;
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  username: string;
}

const AUTH_TOKEN_KEY = 'authToken';
const AUTH_USERNAME_KEY = 'authUsername';

export const authStorage = {
  getToken(): string | null {
    return localStorage.getItem(AUTH_TOKEN_KEY);
  },
  getUsername(): string | null {
    return localStorage.getItem(AUTH_USERNAME_KEY);
  },
  set(auth: AuthResponse): void {
    localStorage.setItem(AUTH_TOKEN_KEY, auth.token);
    localStorage.setItem(AUTH_USERNAME_KEY, auth.username);
  },
  clear(): void {
    localStorage.removeItem(AUTH_TOKEN_KEY);
    localStorage.removeItem(AUTH_USERNAME_KEY);
  },
};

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
    const token = authStorage.getToken();
    const response = await fetch(`${API_BASE_URL}/tickets/${id}`, {
      method: 'PUT',
      headers: {
        'Content-Type': 'application/json',
        ...(token ? { Authorization: `Bearer ${token}` } : {}),
      },
      body: JSON.stringify(request),
    });
    return handleResponse<Ticket>(response);
  },

  async register(request: RegisterRequest): Promise<void> {
    const response = await fetch(`${API_BASE_URL}/auth/register`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(request),
    });
    if (!response.ok) {
      const problem = (await response.json().catch(() => ({}))) as ProblemDetails;
      throw new ApiError(problem, response.status);
    }
  },

  async login(request: LoginRequest): Promise<AuthResponse> {
    const response = await fetch(`${API_BASE_URL}/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(request),
    });
    return handleResponse<AuthResponse>(response);
  },
};
