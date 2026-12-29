import { useEffect, useRef } from 'react';
import { supabase } from '../services/supabaseClient';

export const useTripPointsRealtime = (tripId, onChange, onPlanLockChange) => {
  const onChangeRef = useRef(onChange);
  const onPlanLockChangeRef = useRef(onPlanLockChange);

  useEffect(() => {
    onChangeRef.current = onChange;
  }, [onChange]);

  useEffect(() => {
    onPlanLockChangeRef.current = onPlanLockChange;
  }, [onPlanLockChange]);

  useEffect(() => {
    if (!tripId) return;

    const channel = supabase
      .channel(`trip:${tripId}`, { config: { private: true } })
      .on('broadcast', { event: 'points_changed' }, () => {
        onChangeRef.current?.();
      })
      .on('broadcast', { event: 'plan_lock_changed' }, ({ payload }) => {
        onPlanLockChangeRef.current?.(payload);
      })
      .subscribe((status, err) => {
        if (status === 'CHANNEL_ERROR') console.warn(`Kanał trip:${tripId} odrzucony.`, err);
      });

    return () => {
      supabase.removeChannel(channel);
    };
  }, [tripId]);
};
