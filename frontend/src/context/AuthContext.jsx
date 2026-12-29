import { useState, useEffect, useCallback, useMemo } from 'react';
import { AuthContext } from './authContextInstance';
import { authService } from '../services/AuthService';
import { authStorage, isValidRealtime } from '../services/authStorage';
import { setSupabaseAuth, clearSupabaseAuth } from '../services/supabaseClient';
import { UNAUTHORIZED_EVENT } from '../services/apiClient';

const REFRESH_LEAD_MS = 5 * 60 * 1000;
const REFRESH_RETRY_MS = 30 * 1000;
const SESSION_ENDING_STATUSES = new Set([400, 401, 403]);

const restoreSession = () => {
  const session = authStorage.readSession();
  if (!session) authStorage.clear();
  return session;
};

const toRealtime = (data) => ({
  token: data?.supabaseToken,
  refreshToken: data?.supabaseRefreshToken,
  expiresAt: Number(data?.supabaseExpiresAt),
});

const refreshDelay = (expiresAt) => {
  const msLeft = expiresAt * 1000 - Date.now();
  const lead = Math.min(REFRESH_LEAD_MS, Math.max(msLeft / 2, 0));
  return Math.max(msLeft - lead, 0);
};

const isSameSession = (a, b) =>
  Boolean(a && b) &&
  a.token === b.token &&
  a.user.id === b.user.id &&
  a.user.username === b.user.username &&
  a.realtime.token === b.realtime.token &&
  a.realtime.refreshToken === b.realtime.refreshToken;

export const AuthProvider = ({ children }) => {
  const [session, setSession] = useState(restoreSession);

  const logout = useCallback(() => {
    authStorage.clear();
    clearSupabaseAuth();
    setSession(null);
  }, []);

  const login = useCallback(async (email, password) => {
    const data = await authService.login(email, password);
    const realtime = toRealtime(data);

    if (!data?.token || !data?.user?.id || !isValidRealtime(realtime)) {
      throw new Error('Serwer zwrócił niepełne dane logowania. Spróbuj ponownie.');
    }

    const next = { token: data.token, user: data.user, realtime };
    authStorage.saveSession(next);
    setSupabaseAuth(realtime.token);
    setSession(next);
  }, []);

  const register = useCallback(async (email, username, password) => {
    await authService.register(email, username, password);
  }, []);

  useEffect(() => {
    window.addEventListener(UNAUTHORIZED_EVENT, logout);
    return () => window.removeEventListener(UNAUTHORIZED_EVENT, logout);
  }, [logout]);

  useEffect(() => {
    const handleStorage = (event) => {
      if (!authStorage.isAuthKey(event.key)) return;

      const stored = authStorage.readSession();
      if (!stored) {
        clearSupabaseAuth();
        setSession(null);
        return;
      }

      setSupabaseAuth(stored.realtime.token);
      setSession((prev) => (isSameSession(prev, stored) ? prev : stored));
    };

    window.addEventListener('storage', handleStorage);
    return () => window.removeEventListener('storage', handleStorage);
  }, []);

  const refreshToken = session?.realtime.refreshToken;
  const expiresAt = session?.realtime.expiresAt;

  useEffect(() => {
    if (!refreshToken || !expiresAt) return undefined;

    let cancelled = false;
    let timer = null;

    const refresh = async () => {
      timer = null;

      const stored = authStorage.readSession();
      if (stored && stored.realtime.refreshToken !== refreshToken && stored.realtime.expiresAt > expiresAt) {
        setSupabaseAuth(stored.realtime.token);
        setSession(stored);
        return;
      }

      try {
        const realtime = toRealtime(await authService.refreshRealtimeToken(refreshToken));
        if (cancelled) return;
        if (!isValidRealtime(realtime)) throw new Error('Serwer zwrócił niepełny token.');

        authStorage.saveRealtime(realtime);
        setSupabaseAuth(realtime.token);
        setSession((prev) => (prev ? { ...prev, realtime } : prev));
      } catch (err) {
        if (cancelled) return;
        if (SESSION_ENDING_STATUSES.has(err.status)) {
          logout();
          return;
        }
        timer = setTimeout(refresh, REFRESH_RETRY_MS);
      }
    };

    const handleVisibility = () => {
      if (document.visibilityState !== 'visible' || !timer) return;
      if (refreshDelay(expiresAt) > 0) return;
      clearTimeout(timer);
      refresh();
    };

    timer = setTimeout(refresh, refreshDelay(expiresAt));
    document.addEventListener('visibilitychange', handleVisibility);

    return () => {
      cancelled = true;
      if (timer) clearTimeout(timer);
      document.removeEventListener('visibilitychange', handleVisibility);
    };
  }, [refreshToken, expiresAt, logout]);

  const user = session?.user ?? null;
  const token = session?.token ?? null;

  const value = useMemo(
    () => ({
      user,
      token,
      isLoading: false,
      isAuthenticated: Boolean(token),
      login,
      logout,
      register,
    }),
    [user, token, login, logout, register],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};
