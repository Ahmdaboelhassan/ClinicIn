import {useSyncExternalStore} from "react";

// A value saved in localStorage that re-renders components when it changes.
export function createStore(key: string) {
  const listeners = new Set<() => void>();
  let value = localStorage.getItem(key);

  function subscribe(listener: () => void) {
    listeners.add(listener);
    return () => listeners.delete(listener);
  }

  return {
    get: () => value,
    set(next: string | null) {
      value = next;
      if (next === null) localStorage.removeItem(key);
      else localStorage.setItem(key, next);
      listeners.forEach((listener) => listener());
    },
    use: () => useSyncExternalStore(subscribe, () => value),
  };
}
