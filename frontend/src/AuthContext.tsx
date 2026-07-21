import { createContext, useContext, useMemo, useState } from 'react';
import type { ReactNode } from 'react';
import { api, authStorage, type LoginRequest, type RegisterRequest } from './api';

interface AuthContextValue {
  username: string | null;
  isAuthenticated: boolean;
  login: (request: LoginRequest) => Promise<void>;
  register: (request: RegisterRequest) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [username, setUsername] = useState<string | null>(() => authStorage.getUsername());

  const value = useMemo<AuthContextValue>(
    () => ({
      username,
      isAuthenticated: username !== null,
      async login(request) {
        const auth = await api.login(request);
        authStorage.set(auth);
        setUsername(auth.username);
      },
      async register(request) {
        await api.register(request);
      },
      logout() {
        authStorage.clear();
        setUsername(null);
      },
    }),
    [username],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}
