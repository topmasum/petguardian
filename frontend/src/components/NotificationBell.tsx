"use client";

import { useRouter } from "next/navigation";
import { useCallback, useEffect, useRef, useState } from "react";
import { api } from "@/lib/api";
import { supabase } from "@/lib/supabase";
import { timeAgo } from "@/lib/format";
import type { AppNotification, PagedResult } from "@/lib/types";

/** Bell with an unread badge. Updates live through Supabase Realtime. */
export function NotificationBell({ userId }: { userId: string }) {
  const router = useRouter();
  const [count, setCount] = useState(0);
  const [open, setOpen] = useState(false);
  const [items, setItems] = useState<AppNotification[] | null>(null);
  const ref = useRef<HTMLDivElement>(null);

  const refreshCount = useCallback(() => {
    api<{ count: number }>("/notifications/unread-count").then((r) => setCount(r.count)).catch(() => {});
  }, []);

  useEffect(() => {
    refreshCount();
    const channel = supabase
      .channel(`notifications:${userId}`)
      .on("postgres_changes", { event: "INSERT", schema: "public", table: "notifications", filter: `recipient_id=eq.${userId}` }, () => {
        refreshCount();
        setItems(null); // reload the list next time it opens
      })
      .subscribe();
    return () => { void supabase.removeChannel(channel); };
  }, [userId, refreshCount]);

  useEffect(() => {
    if (!open) return;
    api<PagedResult<AppNotification>>("/notifications?pageSize=8").then((r) => setItems(r.items)).catch(() => setItems([]));
    const onClick = (e: MouseEvent) => { if (!ref.current?.contains(e.target as Node)) setOpen(false); };
    const onKey = (e: KeyboardEvent) => e.key === "Escape" && setOpen(false);
    document.addEventListener("mousedown", onClick);
    document.addEventListener("keydown", onKey);
    return () => { document.removeEventListener("mousedown", onClick); document.removeEventListener("keydown", onKey); };
  }, [open]);

  async function openItem(n: AppNotification) {
    setOpen(false);
    if (!n.isRead) {
      await api(`/notifications/${n.id}/read`, { method: "POST" }).catch(() => {});
      refreshCount();
    }
    if (n.conversationId) router.push(`/messages/${n.conversationId}`);
    else if (n.bookingId) router.push(`/bookings/${n.bookingId}`);
  }

  async function readAll() {
    await api("/notifications/read-all", { method: "POST" }).catch(() => {});
    setCount(0);
    setItems((list) => list?.map((n) => ({ ...n, isRead: true })) ?? null);
  }

  return (
    <div className="relative" ref={ref}>
      <button
        type="button"
        onClick={() => setOpen((o) => !o)}
        aria-expanded={open}
        aria-label={count ? `Notifications, ${count} unread` : "Notifications"}
        className="relative grid h-10 w-10 place-items-center rounded-full ring-1 ring-line hover:ring-heading"
      >
        <svg viewBox="0 0 24 24" className="h-5 w-5" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden>
          <path d="M6 8a6 6 0 1 1 12 0c0 7 3 8 3 8H3s3-1 3-8M10.3 21a1.94 1.94 0 0 0 3.4 0" />
        </svg>
        {count > 0 && (
          <span className="absolute -right-1 -top-1 grid h-5 min-w-5 place-items-center rounded-full bg-green px-1 text-[11px] font-extrabold text-white" aria-hidden>
            {count > 9 ? "9+" : count}
          </span>
        )}
      </button>

      {open && (
        <div className="card absolute right-0 mt-2 w-[min(22rem,calc(100vw-2rem))] overflow-hidden">
          <div className="flex items-center justify-between border-b border-line px-4 py-3">
            <h2 className="text-base tracking-normal">Notifications</h2>
            {count > 0 && <button type="button" className="btn btn-link text-sm" onClick={readAll}>Mark all as read</button>}
          </div>
          {items === null ? (
            <p className="px-4 py-6 text-center text-muted">Loading…</p>
          ) : items.length === 0 ? (
            <p className="px-4 py-6 text-center text-muted">You&rsquo;re all caught up.</p>
          ) : (
            <ul className="max-h-96 divide-y divide-line overflow-y-auto">
              {items.map((n) => (
                <li key={n.id}>
                  <button type="button" onClick={() => openItem(n)} className={`flex w-full gap-3 px-4 py-3 text-left hover:bg-soft ${n.isRead ? "" : "bg-mint/50"}`}>
                    <span className={`mt-2 h-2 w-2 shrink-0 rounded-full ${n.isRead ? "bg-transparent" : "bg-green"}`} aria-hidden />
                    <span className="min-w-0">
                      <span className="block font-bold text-heading">{n.title}</span>
                      <span className="block text-sm text-muted">{n.body}</span>
                      <span className="block text-xs text-muted">{timeAgo(n.createdAt)}</span>
                    </span>
                  </button>
                </li>
              ))}
            </ul>
          )}
        </div>
      )}
    </div>
  );
}
