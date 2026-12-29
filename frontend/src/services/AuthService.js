import apiClient, { toApiError } from './apiClient';

export const authService = {
  register: async (email, username, password) => {
    try {
      const res = await apiClient.post('/users/register', { email, username, password });
      return res.data ?? {};
    } catch (err) {
      throw toApiError(err, 'Nie udało się założyć konta.');
    }
  },

  login: async (email, password) => {
    try {
      const res = await apiClient.post('/users/login', { email, password });
      return res.data;
    } catch (err) {
      throw toApiError(err, 'Nieprawidłowy e-mail lub hasło.');
    }
  },

  refreshRealtimeToken: async (refreshToken) => {
    try {
      const res = await apiClient.post('/users/realtime-token', { refreshToken });
      return res.data;
    } catch (err) {
      throw toApiError(err, 'Nie udało się odświeżyć połączenia na żywo.');
    }
  },

  checkUsername: async (username, { signal } = {}) => {
    try {
      const res = await apiClient.get('/users/username-available', { params: { username }, signal });
      return typeof res.data?.available === 'boolean' ? res.data.available : null;
    } catch (err) {
      const apiError = toApiError(err, '');
      if (apiError.canceled) throw apiError;
      return null;
    }
  },
};
