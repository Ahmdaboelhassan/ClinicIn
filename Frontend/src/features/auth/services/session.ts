import {createStore} from "../../../store";
import {queryClient} from "../../../shared/queryClient";
import type {Session} from "../types";

export const sessionStore = createStore("session");

export function parse(value: string | null): Session | null {
  return value ? (JSON.parse(value) as Session) : null;
}

export const getSession = () => parse(sessionStore.get());
export const save = (session: Session) => sessionStore.set(JSON.stringify(session));

// Cached data belongs to the signed in user, so it goes with the session.
export function logout() {
  sessionStore.set(null);
  queryClient.clear();
}

// Super admin only: the backend ignores this for everyone else.
export function openClinic(name: string) {
  const session = getSession();
  if (!session) return;
  save({...session, openClinic: name});
  // Everything cached belongs to the previous clinic.
  queryClient.resetQueries();
}
