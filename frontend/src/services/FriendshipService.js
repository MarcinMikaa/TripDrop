import apiClient, { toApiError } from './apiClient';

export const friendshipService = {
  searchUsers: async (term) => {
    try {
      const res = await apiClient.get('/friendships/search', { params: { term } });
      return res.data;
    } catch (err) {
      throw toApiError(err, 'Nie udało się wyszukać użytkowników.');
    }
  },

  getPending: async () => {
    try {
      const res = await apiClient.get('/friendships/pending');
      return res.data;
    } catch (err) {
      throw toApiError(err, 'Nie udało się pobrać zaproszeń.');
    }
  },

  getFriends: async () => {
    try {
      const res = await apiClient.get('/friendships');
      return res.data;
    } catch (err) {
      throw toApiError(err, 'Nie udało się pobrać znajomych.');
    }
  },

  sendInvite: async (addresseeId) => {
    try {
      const res = await apiClient.post('/friendships/invite', { addresseeId });
      return res.data;
    } catch (err) {
      throw toApiError(err, 'Nie udało się wysłać zaproszenia.');
    }
  },

  accept: async (friendshipId) => {
    try {
      await apiClient.post(`/friendships/${friendshipId}/accept`);
    } catch (err) {
      throw toApiError(err, 'Nie udało się zaakceptować zaproszenia.');
    }
  },

  reject: async (friendshipId) => {
    try {
      await apiClient.post(`/friendships/${friendshipId}/reject`);
    } catch (err) {
      throw toApiError(err, 'Nie udało się odrzucić zaproszenia.');
    }
  },
};
