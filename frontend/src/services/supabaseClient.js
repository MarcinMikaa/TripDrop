import { createClient } from '@supabase/supabase-js';
import { authStorage } from './authStorage';

const SUPABASE_URL = import.meta.env.VITE_SUPABASE_URL;
const SUPABASE_ANON_KEY = import.meta.env.VITE_SUPABASE_ANON_KEY;

let realtimeToken = authStorage.readSession()?.realtime.token ?? null;

export const supabase = createClient(SUPABASE_URL, SUPABASE_ANON_KEY, {
  accessToken: async () => realtimeToken,
  realtime: { params: { eventsPerSecond: 25 } },
});

const applyRealtimeToken = () =>
  supabase.realtime.setAuth().catch((err) => {
    console.warn('Nie udało się przekazać tokena do Supabase Realtime.', err);
  });

export const setSupabaseAuth = (token) => {
  realtimeToken = token || null;
  return applyRealtimeToken();
};

export const clearSupabaseAuth = async () => {
  realtimeToken = null;
  try {
    await supabase.removeAllChannels();
  } catch (err) {
    console.warn('Nie udało się zamknąć kanałów Supabase Realtime.', err);
  }
  await applyRealtimeToken();
};
