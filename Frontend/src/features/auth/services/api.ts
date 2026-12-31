import type {Session} from "../types";
import {ApiError, request, tenantHeader} from "./http";
import {getSession, save} from "./session";
import {refresh} from "./tokens";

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

// Picks up pages that an admin changed since the last visit.
export async function reloadAccess() {
  const access = await api<Pick<Session, "userName" | "role" | "pages">>("/api/app/auth/my-access");
  const session = getSession();
  if (session) save({...session, ...access});
  return access;
}
