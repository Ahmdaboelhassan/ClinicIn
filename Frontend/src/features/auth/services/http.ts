export class ApiError extends Error {
  status: number;

  constructor(status: number, message: string) {
    super(message);
    this.status = status;
  }
}

export function tenantHeader(clinic: string): Record<string, string> {
  return clinic ? {__tenant: clinic} : {};
}

// Cookies are left out: the API is called with the bearer token only.
export async function request<T>(url: string, init: RequestInit): Promise<T> {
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
