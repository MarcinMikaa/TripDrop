import { useEffect, useRef } from 'react';
import { supabase } from '../services/supabaseClient';

export const useFriendRequestsRealtime = (userId, onChange) => {
  const onChangeRef = useRef(onChange);

  useEffect(() => {
    onChangeRef.current = onChange;
  }, [onChange]);

  useEffect(() => {
    if (!userId) return;

    const channel = supabase
      .channel(`user:${userId}`, { config: { private: true } })
      .on('broadcast', { event: 'friend_requests_changed' }, () => {
        onChangeRef.current?.();
      })
      .subscribe((status, err) => {
        if (status === 'CHANNEL_ERROR') console.warn(`Kanał user:${userId} odrzucony.`, err);
      });

    return () => {
      supabase.removeChannel(channel);
    };
  }, [userId]);
};
