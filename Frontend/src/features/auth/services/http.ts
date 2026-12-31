import {getLang} from "../../../i18n";

export class ApiError extends Error {
  status: number;

  constructor(status: number, message: string) {
    super(message);
    this.status = status;
  }
}

// Every endpoint answers with {isSucceed, message, data}. Returns the data.
export async function request<T>(url: string, init: RequestInit): Promise<T> {
  const response = await fetch(url, {
    ...init,
    headers: {"Content-Type": "application/json", "Accept-Language": getLang(), ...init.headers},
  });
  const text = await response.text();
  let body;
  try {
    body = text ? JSON.parse(text) : undefined;
  } catch {
    body = undefined;
  }

  if (!response.ok) {
    throw new ApiError(response.status, body?.message ?? body?.title ?? response.statusText);
  }
  return body?.data as T;
}
