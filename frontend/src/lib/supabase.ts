import { createClient } from "@supabase/supabase-js";

const url = process.env.NEXT_PUBLIC_SUPABASE_URL;
const key = process.env.NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY;

if (!url || !key) {
  throw new Error("Missing NEXT_PUBLIC_SUPABASE_URL or NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY in .env.local");
}

/**
 * Browser Supabase client. Used ONLY for sign-in/sign-up and live updates (Realtime).
 * All data reads and writes go through our ASP.NET Core API.
 */
export const supabase = createClient(url, key, {
  auth: { persistSession: true, autoRefreshToken: true },
});

/** Public URL of an image stored in the "public-media" bucket. */
export function imageUrl(path: string | null | undefined): string | null {
  return path ? `${url}/storage/v1/object/public/public-media/${path}` : null;
}
