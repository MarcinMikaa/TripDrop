import axios from 'axios';
import { authStorage } from './authStorage';

const API_BASE = import.meta.env.VITE_API_URL || 'http://localhost:5206';

export const UNAUTHORIZED_EVENT = 'tripdrop:unauthorized';

const apiClient = axios.create({
  baseURL: `${API_BASE}/api`,
  headers: {
    'Content-Type': 'application/json',
  },
});

apiClient.interceptors.request.use((config) => {
  const token = authStorage.getToken();

  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401 && error.config?.headers?.Authorization) {
      window.dispatchEvent(new Event(UNAUTHORIZED_EVENT));
    }
    return Promise.reject(error);
  },
);

export const toApiError = (err, fallback) => {
  if (axios.isCancel(err)) {
    return Object.assign(new Error('Zapytanie przerwane.'), { name: 'AbortError', canceled: true });
  }
  if (!err.response) {
    return Object.assign(new Error('Brak połączenia z serwerem.'), { status: 0 });
  }
  const body = err.response.data;
  const message = body?.error || body?.Error || body?.message || body?.detail || fallback;
  return Object.assign(new Error(message), {
    status: err.response.status,
  });
};

export default apiClient;
