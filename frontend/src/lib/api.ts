import { supabase } from "./supabase";
import type { ProblemDetails } from "./types";

const API_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5153/api/v1";

/** An API error with the server's problem details attached. */
export class ApiError extends Error {
  constructor(public status: number, public problem: ProblemDetails) {
    super(problem.detail ?? problem.title ?? `Request failed (${status})`);
  }

  /** First message for a field, e.g. error.field("fullName"). */
  field(name: string): string | undefined {
    return this.problem.errors?.[name]?.[0];
  }
}

type Body = object | FormData | undefined;

/**
 * Calls our API with the signed-in user's token.
 * Throws ApiError with the server's message on 4xx/5xx.
 */
export async function api<T>(path: string, options: { method?: string; body?: Body } = {}): Promise<T> {
  const { data } = await supabase.auth.getSession();
  const token = data.session?.access_token;

  const headers: Record<string, string> = {};
  if (token) headers.Authorization = `Bearer ${token}`;

  let body: BodyInit | undefined;
  if (options.body instanceof FormData) {
    body = options.body; // the browser sets the multipart boundary itself
  } else if (options.body !== undefined) {
    headers["Content-Type"] = "application/json";
    body = JSON.stringify(options.body);
  }

  let response: Response;
  try {
    response = await fetch(`${API_URL}${path}`, { method: options.method ?? "GET", headers, body });
  } catch {
    throw new ApiError(0, { title: "Can't reach the server", detail: "Check your connection and try again." });
  }

  if (response.status === 204) return undefined as T;

  const text = await response.text();
  const json = text ? JSON.parse(text) : undefined;

  if (!response.ok) {
    throw new ApiError(response.status, (json as ProblemDetails) ?? { title: response.statusText });
  }
  return json as T;
}
