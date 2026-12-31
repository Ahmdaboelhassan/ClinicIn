import {createStore} from "./store";
import type {PageId} from "./shared/pages";
import {queryClient} from "./shared/queryClient";

// Tokens come from the backend's OpenIddict server, the allowed pages from AuthAppService.
export const Role = {SuperAdmin: "superadmin", Admin: "admin", Doctor: "Doctor", Receptionist: "Receptionist"} as const;

export type Session = {
  clinic: string; // tenant name used to sign in, empty for the host
  openClinic?: string; // the clinic a super admin is looking at
  accessToken: string;
  refreshToken: string;
  expiresAt: number;
  userName: string;
  role: string;
  pages: PageId[];
};

type Tokens = Pick<Session, "clinic" | "accessToken" | "refreshToken" | "expiresAt">;

const store = createStore("session");

function parse(value: string | null): Session | null {
  return value ? (JSON.parse(value) as Session) : null;
}

const getSession = () => parse(store.get());
const save = (session: Session) => store.set(JSON.stringify(session));

export const useSession = () => parse(store.use());
// Cached data belongs to the signed in user, so it goes with the session.
export function logout() {
  store.set(null);
  queryClient.clear();
}
export const hasPage = (session: Session, page: PageId) => session.role === Role.SuperAdmin || session.role === Role.Admin || session.pages.includes(page);

export class ApiError extends Error {
  status: number;

  constructor(status: number, message: string) {
    super(message);
    this.status = status;
  }
}

function tenantHeader(clinic: string): Record<string, string> {
  return clinic ? {__tenant: clinic} : {};
}

// Cookies are left out: the API is called with the bearer token only.
async function request<T>(url: string, init: RequestInit): Promise<T> {
  const response = await fetch(url, {...init, credentials: "omit"});
  const text = await response.text();
  let body;
  try {
    body = text ? JSON.parse(text) : undefined;
  } catch {
    body = undefined;
  }

  if (!response.ok) {
    throw new ApiError(response.status, body?.error_description ?? body?.error?.message ?? response.statusText);
  }
  return body as T;
}

async function requestTokens(clinic: string, params: Record<string, string>): Promise<Tokens> {
  const data = await request<{access_token: string; refresh_token: string; expires_in: number}>("/connect/token", {
    method: "POST",
    headers: tenantHeader(clinic),
    body: new URLSearchParams({client_id: "ClinicIn_App", ...params}),
  });

  return {
    clinic,
    accessToken: data.access_token,
    refreshToken: data.refresh_token,
    expiresAt: Date.now() + data.expires_in * 1000,
  };
}

async function loadAccess(tokens: Tokens) {
  const access = await request<Pick<Session, "userName" | "role" | "pages">>("/api/app/auth/my-access", {
    headers: {...tenantHeader(tokens.clinic), Authorization: `Bearer ${tokens.accessToken}`},
  });
  save({...tokens, ...access});
}

export async function login(clinic: string, userName: string, password: string) {
  const tokens = await requestTokens(clinic, {
    grant_type: "password",
    scope: "ClinicIn offline_access",
    username: userName,
    password,
  });
  await loadAccess(tokens);
}

// Shared so that parallel requests use the refresh token only once.
let refreshing: Promise<void> | null = null;

function refresh(): Promise<void> {
  refreshing ??= (async () => {
    const session = getSession();
    if (!session) return;
    try {
      const tokens = await requestTokens(session.clinic, {
        grant_type: "refresh_token",
        refresh_token: session.refreshToken,
      });
      save({...session, ...tokens});
    } catch (error) {
      // A rejected refresh token ends the session, a network failure does not.
      if (error instanceof ApiError && error.status < 500) logout();
      throw error;
    }
  })().finally(() => (refreshing = null));

  return refreshing;
}

// Use for every call to the API: adds the token and renews it when it has expired.
export async function api<T>(url: string, method = "GET", body?: unknown): Promise<T> {
  const session = getSession();
  if (session && session.expiresAt - Date.now() < 60_000) await refresh();

  const send = () => {
    const current = getSession();
    if (!current) throw new ApiError(401, "Not signed in");
    return request<T>(url, {
      method,
      headers: {
        ...tenantHeader(current.openClinic ?? current.clinic),
        Authorization: `Bearer ${current.accessToken}`,
        "Content-Type": "application/json",
      },
      body: body === undefined ? undefined : JSON.stringify(body),
    });
  };

  try {
    return await send();
  } catch (error) {
    if (!(error instanceof ApiError) || error.status !== 401) throw error;
    await refresh();
    return send();
  }
}

// Super admin only: the backend ignores this for everyone else.
export function openClinic(name: string) {
  const session = getSession();
  if (!session) return;
  save({...session, openClinic: name});
  // Everything cached belongs to the previous clinic.
  queryClient.resetQueries();
}

// Picks up pages that an admin changed since the last visit.
export async function reloadAccess() {
  const access = await api<Pick<Session, "userName" | "role" | "pages">>("/api/app/auth/my-access");
  const session = getSession();
  if (session) save({...session, ...access});
  return access;
}
