import {getLang, getT} from "../../../i18n";
import {notify, type Message} from "../../../shared/notifications";

export class ApiError extends Error {
  status: number;

  constructor(status: number, message: string) {
    super(message);
    this.status = status;
  }
}

// Every endpoint answers with {isSucceed, statusCode, message, data}. Shows the message and returns the data.
export async function request<T>(url: string, init: RequestInit): Promise<T> {
  let response: Response;
  try {
    response = await fetch(url, {
      ...init,
      headers: {"Content-Type": "application/json", "Accept-Language": getLang(), ...init.headers},
    });
  } catch (error) {
    notify({type: "error", body: getT().networkError});
    throw error;
  }
  const text = await response.text();
  let body;
  try {
    body = text ? JSON.parse(text) : undefined;
  } catch {
    body = undefined;
  }

  const message: Message | undefined = body?.message ?? undefined;
  if (!response.ok) {
    const error = message?.body ?? body?.title ?? response.statusText;
    // A 401 without a message is an expired session, which goes to the login page by itself.
    if (message || response.status !== 401) notify(message ?? {type: "error", body: error});
    throw new ApiError(response.status, error);
  }
  if (message) notify(message);
  return body?.data as T;
}
