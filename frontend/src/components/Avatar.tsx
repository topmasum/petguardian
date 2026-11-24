import { imageUrl } from "@/lib/supabase";

/** Round picture, or the person's initials on a colored disc. */
export function Avatar({ name, path, size = 40 }: { name: string; path?: string | null; size?: number }) {
  const url = imageUrl(path);
  const initials = name.split(" ").filter(Boolean).slice(0, 2).map((w) => w[0]!.toUpperCase()).join("") || "?";
  const style = { width: size, height: size, fontSize: size * 0.4 };

  if (url) {
    // eslint-disable-next-line @next/next/no-img-element
    return <img src={url} alt="" style={style} className="shrink-0 rounded-full object-cover ring-2 ring-surface" />;
  }
  return (
    <span
      style={style}
      className="grid shrink-0 place-items-center rounded-full bg-mint font-bold text-green-ink"
      aria-hidden
    >
      {initials}
    </span>
  );
}
