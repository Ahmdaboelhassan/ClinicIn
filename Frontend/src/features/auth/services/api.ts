import type {Access, Session} from "../types";
import {ApiError, request} from "./http";
import {getSession, logout, save} from "./session";

// Use for every call to the API: adds the token, and signs out when it is no longer accepted.
export async function api<T>(url: string, method = "GET", body?: unknown): Promise<T> {
  const session = getSession();
  if (!session) throw new ApiError(401, "Not signed in");

  try {
    return await request<T>(url, {
      method,
      headers: {Authorization: `Bearer ${session.token}`},
      body: body === undefined ? undefined : JSON.stringify(body),
    });
  } catch (error) {
    if (error instanceof ApiError && error.status === 401) logout();
    throw error;
  }
}

export async function login(tenantCode: string, userName: string, password: string) {
  save(await request<Session>("/api/v1/Auth/Login", {
    method: "POST",
    body: JSON.stringify({tenantCode, userName, password}),
  }));
}

// Picks up pages that an admin changed since the last visit.
export async function reloadAccess() {
  const access = await api<Access>("/api/v1/Auth/Me");
  const session = getSession();
  if (session) save({...session, ...access});
  return access;
}
