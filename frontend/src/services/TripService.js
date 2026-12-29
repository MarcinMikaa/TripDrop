import apiClient, { toApiError } from './apiClient';

export const tripService = {
  getAll: async () => {
    try {
      const res = await apiClient.get('/trips');
      return res.data;
    } catch (err) {
      throw toApiError(err, 'Nie udało się pobrać wycieczek.');
    }
  },

  getById: async (id) => {
    try {
      const res = await apiClient.get(`/trips/${id}`);
      return res.data;
    } catch (err) {
      throw toApiError(err, 'Nie udało się pobrać wycieczki.');
    }
  },

  create: async (data) => {
    try {
      const res = await apiClient.post('/trips', data);
      return res.data;
    } catch (err) {
      throw toApiError(err, 'Nie udało się utworzyć wycieczki.');
    }
  },

  update: async (id, data) => {
    try {
      await apiClient.put(`/trips/${id}`, data);
    } catch (err) {
      throw toApiError(err, 'Nie udało się zapisać zmian.');
    }
  },

  delete: async (id) => {
    try {
      await apiClient.delete(`/trips/${id}`);
    } catch (err) {
      throw toApiError(err, 'Nie udało się usunąć wycieczki.');
    }
  },

  addParticipant: async (tripId, userId) => {
    try {
      await apiClient.post(`/trips/${tripId}/participants`, { userId });
    } catch (err) {
      throw toApiError(err, 'Nie udało się dodać uczestnika.');
    }
  },

  removeParticipant: async (tripId, userId) => {
    try {
      await apiClient.delete(`/trips/${tripId}/participants/${userId}`);
    } catch (err) {
      throw toApiError(err, 'Nie udało się usunąć uczestnika.');
    }
  },

  leave: async (id) => {
    try {
      await apiClient.post(`/trips/${id}/leave`);
    } catch (err) {
      throw toApiError(err, 'Nie udało się opuścić wycieczki.');
    }
  },

  lockPlan: async (id) => {
    try {
      const res = await apiClient.put(`/trips/${id}/plan-lock`);
      return res.data;
    } catch (err) {
      throw toApiError(err, 'Nie udało się zamknąć planu.');
    }
  },

  unlockPlan: async (id) => {
    try {
      const res = await apiClient.delete(`/trips/${id}/plan-lock`);
      return res.data;
    } catch (err) {
      throw toApiError(err, 'Nie udało się wznowić planowania.');
    }
  },
};
