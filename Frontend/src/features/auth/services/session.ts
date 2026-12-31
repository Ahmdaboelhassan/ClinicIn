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

// Replaces the session with one for another clinic (super admin only).
export function switchSession(session: Session) {
  save(session);
  // Everything cached belongs to the previous clinic.
  queryClient.resetQueries();
}
