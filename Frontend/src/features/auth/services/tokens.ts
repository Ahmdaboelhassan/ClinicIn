import type {Session, Tokens} from "../types";
import {ApiError, request, tenantHeader} from "./http";
import {getSession, logout, save} from "./session";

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

export function refresh(): Promise<void> {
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
