import apiClient, { toApiError } from './apiClient';

export const tripPointService = {
  getByTripId: async (tripId) => {
    try {
      const res = await apiClient.get(`/trips/${tripId}/points`);
      return res.data;
    } catch (err) {
      throw toApiError(err, 'Nie udało się pobrać pinezek.');
    }
  },

  getNearby: async (tripId, { lat, lng, excludeId, radius, limit } = {}) => {
    try {
      const res = await apiClient.get(`/trips/${tripId}/points/nearby`, {
        params: {
          lat,
          lng,
          excludeId: excludeId || undefined,
          radius: radius || undefined,
          limit: limit || undefined,
        },
      });
      return res.data;
    } catch (err) {
      throw toApiError(err, 'Nie udało się wyszukać pobliskich pinezek.');
    }
  },

  create: async (tripId, data) => {
    try {
      const res = await apiClient.post(`/trips/${tripId}/points`, data);
      return res.data;
    } catch (err) {
      throw toApiError(err, 'Nie udało się dodać pinezki.');
    }
  },

  update: async (tripId, pointId, data) => {
    try {
      await apiClient.put(`/trips/${tripId}/points/${pointId}`, data);
    } catch (err) {
      throw toApiError(err, 'Nie udało się zaktualizować pinezki.');
    }
  },

  delete: async (tripId, pointId) => {
    try {
      await apiClient.delete(`/trips/${tripId}/points/${pointId}`);
    } catch (err) {
      throw toApiError(err, 'Nie udało się usunąć pinezki.');
    }
  },
};
