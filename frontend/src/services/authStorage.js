const KEYS = {
  token: 'jwt_token',
  user: 'auth_user',
  realtimeToken: 'supabase_token',
  realtimeRefreshToken: 'supabase_refresh_token',
  realtimeExpiresAt: 'supabase_token_expires_at',
};

const ALL_KEYS = Object.values(KEYS);

const read = (key) => {
  try {
    return localStorage.getItem(key);
  } catch {
    return null;
  }
};

const write = (key, value) => {
  try {
    if (value === null || value === undefined) localStorage.removeItem(key);
    else localStorage.setItem(key, value);
    return true;
  } catch {
    return false;
  }
};

const parseUser = (raw) => {
  if (!raw) return null;
  try {
    const user = JSON.parse(raw);
    return typeof user?.id === 'string' && typeof user?.username === 'string' ? user : null;
  } catch {
    return null;
  }
};

export const isValidRealtime = (realtime) =>
  Boolean(
    realtime?.token &&
      realtime?.refreshToken &&
      Number.isFinite(realtime?.expiresAt) &&
      realtime.expiresAt > 0,
  );

export const authStorage = {
  getToken: () => read(KEYS.token),

  readSession: () => {
    const token = read(KEYS.token);
    const user = parseUser(read(KEYS.user));
    const realtime = {
      token: read(KEYS.realtimeToken),
      refreshToken: read(KEYS.realtimeRefreshToken),
      expiresAt: Number(read(KEYS.realtimeExpiresAt)),
    };

    if (!token || !user || !isValidRealtime(realtime)) return null;
    return { token, user, realtime };
  },

  saveSession: ({ token, user, realtime }) => {
    write(KEYS.token, token);
    write(KEYS.user, JSON.stringify(user));
    authStorage.saveRealtime(realtime);
  },

  saveRealtime: ({ token, refreshToken, expiresAt }) => {
    write(KEYS.realtimeToken, token);
    write(KEYS.realtimeRefreshToken, refreshToken);
    write(KEYS.realtimeExpiresAt, String(expiresAt));
  },

  clear: () => {
    ALL_KEYS.forEach((key) => write(key, null));
  },

  isAuthKey: (key) => key === null || ALL_KEYS.includes(key),
};
