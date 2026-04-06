import React, { createContext, useState, useContext, useCallback } from 'react';
import { authApi } from '../api';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => {
    const stored = localStorage.getItem('pharmacy_user');
    return stored ? JSON.parse(stored) : null;
  });

  const login = useCallback(async (username, password) => {
    const data = await authApi.login({ username, password });
    const userData = { token: data.token, username: data.username, role: data.role, expiresAt: data.expiresAt };
    localStorage.setItem('pharmacy_user', JSON.stringify(userData));
    setUser(userData);
    return userData;
  }, []);

  const register = useCallback(async (username, password, role) => {
    const data = await authApi.register({ username, password, role });
    const userData = { token: data.token, username: data.username, role: data.role, expiresAt: data.expiresAt };
    localStorage.setItem('pharmacy_user', JSON.stringify(userData));
    setUser(userData);
    return userData;
  }, []);

  const logout = useCallback(() => {
    localStorage.removeItem('pharmacy_user');
    setUser(null);
  }, []);

  const value = { user, login, register, logout };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) throw new Error('useAuth must be used within AuthProvider');
  return context;
}
