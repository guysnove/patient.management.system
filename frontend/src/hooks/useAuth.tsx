// hooks/useAuth.ts — Custom React hook for authentication state management.
//
// WHAT'S A CONTEXT + HOOK?
// React Context is a way to share data across ALL components without passing
// props down through every level (called "prop drilling"). The useAuth hook
// gives any component access to the current user, login/logout functions, etc.
//
// When a user logs in, we store their JWT token in localStorage (persists
// across page refreshes) and their info in React state (available instantly
// to all components via context).

import React, { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import { AuthResponse, LoginCredentials, RegisterCredentials } from '../types';
import { authApi } from '../services/api';

// Define the shape of our auth context.
interface AuthContextType {
  user: AuthResponse | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (credentials: LoginCredentials) => Promise<void>;
  register: (credentials: RegisterCredentials) => Promise<void>;
  logout: () => void;
}

// Create the context with a default value of undefined.
const AuthContext = createContext<AuthContextType | undefined>(undefined);

// The Provider component wraps the entire app and makes auth state available.
export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthResponse | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  // On app startup, check if there's a stored token from a previous session.
  useEffect(() => {
    const storedUser = localStorage.getItem('user');
    const storedToken = localStorage.getItem('token');
    
    if (storedUser && storedToken) {
      try {
        const parsed = JSON.parse(storedUser);
        // Check if the token has expired.
        if (new Date(parsed.expiresAt) > new Date()) {
          setUser(parsed);
        } else {
          // Token expired — clean up.
          localStorage.removeItem('user');
          localStorage.removeItem('token');
        }
      } catch {
        localStorage.removeItem('user');
        localStorage.removeItem('token');
      }
    }
    setIsLoading(false);
  }, []);

  const login = async (credentials: LoginCredentials) => {
    const response = await authApi.login(credentials);
    localStorage.setItem('token', response.token);
    localStorage.setItem('user', JSON.stringify(response));
    setUser(response);
  };

  const register = async (credentials: RegisterCredentials) => {
    const response = await authApi.register(credentials);
    localStorage.setItem('token', response.token);
    localStorage.setItem('user', JSON.stringify(response));
    setUser(response);
  };

  const logout = () => {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    setUser(null);
  };

  return (
    <AuthContext.Provider value={{
      user,
      isAuthenticated: !!user,
      isLoading,
      login,
      register,
      logout,
    }}>
      {children}
    </AuthContext.Provider>
  );
}

// Custom hook for consuming the auth context.
// Any component can call: const { user, login, logout } = useAuth();
export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}
