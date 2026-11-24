"use client";

import { useCallback, useEffect, useState } from "react";
import { api, ApiError } from "./api";

/** Load data from the API for a page. Re-runs when `path` changes; null skips the request. */
export function useApi<T>(path: string | null) {
  const [data, setData] = useState<T | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(path !== null);
  const [tick, setTick] = useState(0);

  useEffect(() => {
    if (path === null) return;
    let active = true;
    setLoading(true); // eslint-disable-line react-hooks/set-state-in-effect
    setError(null);
    api<T>(path)
      .then((d) => active && setData(d))
      .catch((e) => active && setError(e instanceof ApiError ? e.message : "Something went wrong."))
      .finally(() => active && setLoading(false));
    return () => { active = false; };
  }, [path, tick]);

  const reload = useCallback(() => setTick((t) => t + 1), []);
  return { data, error, loading, reload, setData };
}
